# Database schema

The schema is managed by Liquibase (see [changelog](../changelog/Readme.md)). This diagram reflects the
initial schema (`schema/01`) plus changeset `02-1`, which adds the role dimension to feature flag statuses.

```mermaid
erDiagram
    products {
        uuid id PK
        text name UK "not null"
        text description
    }

    environments {
        uuid id PK
        text name UK "not null"
        text description
    }

    roles {
        uuid id PK
        text name UK "not null"
        text description
    }

    feature_groups {
        uuid id PK
        text name UK "not null"
        text description
        uuid product_id FK
    }

    feature_flags {
        uuid id PK
        text name UK "not null"
        text description
        uuid product_id FK
        uuid group_id FK
    }

    feature_flag_statuses {
        uuid id PK
        uuid product_id FK "not null, scope key"
        uuid group_id FK "not null, scope key"
        uuid flag_id FK "null = group-level status, scope key"
        uuid environment_id FK "null = all environments, scope key"
        uuid role_id FK "null = all roles, scope key"
        text activation_type "not null: manual | scheduled"
        boolean manual_enabled
        timestamptz activate_after
        timestamptz expire_at
        timestamptz updated_at "not null, default now()"
        text updated_by "not null"
    }

    products       |o--o{ feature_groups        : "product_id"
    products       |o--o{ feature_flags         : "product_id"
    feature_groups |o--o{ feature_flags         : "group_id"

    products       ||--o{ feature_flag_statuses : "product_id (cascade)"
    feature_groups ||--o{ feature_flag_statuses : "group_id (cascade)"
    feature_flags  |o--o{ feature_flag_statuses : "flag_id (cascade)"
    environments   |o--o{ feature_flag_statuses : "environment_id"
    roles          |o--o{ feature_flag_statuses : "role_id (cascade)"
```

## Reading the diagram

- `||` means exactly one. `|o` means zero or one (a nullable foreign key).
- On `feature_flag_statuses`, a NULL `flag_id`, `environment_id` or `role_id` means the row applies to all of them.
  For example, a row with a NULL `flag_id` is the status for the whole group.

## Constraints not shown in the diagram

- **Scope key:** `unique nulls not distinct (product_id, group_id, flag_id, environment_id, role_id)`.
  Because NULLs are treated as equal, duplicate wildcard rows are rejected. This needs PostgreSQL 15 or later.
- **Activation rules:**
  - A `manual` row must have `manual_enabled` set and `activate_after` left null.
  - A `scheduled` row must have `activate_after` set.
- **Expiry:** `expire_at` must be in the future for `manual` rows, and later than `activate_after` for `scheduled` rows.
- **Extensions:** `uuid-ossp` provides the default IDs. `citext` is also installed.
