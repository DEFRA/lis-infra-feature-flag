-- liquibase formatted sql

-- changeset system:initial-seed-3
-- comment: Reference data and an example configuration that shows every feature of the evaluation rules.
--   Statuses apply to one environment and role, or to all of them when environment or role is null.
--   The most specific scope wins, environment before role. A flag override only applies when its scope also has an
--   active group row. See "How flags are evaluated" in the README.

INSERT INTO products (id, name, description) VALUES
  ('89a3622a-00c4-405b-be14-dcb31be6e4f5', 'LIS', 'The Livestock Information System'),
  ('0649956e-cecd-4e43-99b5-974867bf701c', 'Example', 'An example product showing how to configure flags');

INSERT INTO environments (id, name, description) VALUES
  ('429e63ac-4046-472c-8a47-5ae29a8d1024', 'dev', 'The Development Environment'),
  ('71eefac2-a066-4de4-bde4-369d45e1e5bc', 'test', 'The Test Environment'),
  ('404bfb4a-3396-4d3f-9564-8698071eeb7a', 'perf-test', 'The Performance Test Environment'),
  ('aa0f1cbf-f26b-41b5-b3cc-58edde1b1fb4', 'ext-test', 'The External Test Environment'),
  ('dae37e0c-029b-452f-8853-bd64cf7f87bb', 'prod', 'The Production Environment');

INSERT INTO roles (id, name, description) VALUES
  ('2fae05f1-a7d7-443f-98c7-6dd2a52464b9', 'keeper', 'Livestock keepers'),
  ('692e8c48-8392-4a48-a794-91c2a04d9e26', 'agent', 'Agents acting for keepers'),
  ('c6b7cba0-4866-4668-8e6d-4c4f593beebf', 'staff', 'Defra and APHA staff');

INSERT INTO feature_groups (id, product_id, name, description) VALUES
  ('0a629f9f-2d25-4ac5-afbf-e821f5c6e7d1', '89a3622a-00c4-405b-be14-dcb31be6e4f5', 'Cattle_Register', 'Cattle registration features'),
  ('96b3fb0f-280e-416d-b745-beaef997f6eb', '89a3622a-00c4-405b-be14-dcb31be6e4f5', 'Cattle_Death', 'Cattle death reporting features'),
  ('8c37ad16-2ea5-4aad-aa0d-1b608ac530b2', '89a3622a-00c4-405b-be14-dcb31be6e4f5', 'Cattle_Movement', 'Cattle movement features, not configured yet'),
  ('20c1fbaf-6fc7-4062-a9b2-8c2614b71490', '0649956e-cecd-4e43-99b5-974867bf701c', 'Example_Reporting', 'Example reporting features');

INSERT INTO feature_flags (id, product_id, group_id, name, description) VALUES
  ('83bf35f9-fd59-4c8a-b70a-7d95a1aab2b1', '89a3622a-00c4-405b-be14-dcb31be6e4f5', '0a629f9f-2d25-4ac5-afbf-e821f5c6e7d1', 'basic_details', 'Show basic details questions'),
  ('83bf35f9-fd59-4c8a-b70a-7d95a1aab2b2', '89a3622a-00c4-405b-be14-dcb31be6e4f5', '0a629f9f-2d25-4ac5-afbf-e821f5c6e7d1', 'dam_details', 'Show dam details questions'),
  ('83bf35f9-fd59-4c8a-b70a-7d95a1aab2b3', '89a3622a-00c4-405b-be14-dcb31be6e4f5', '0a629f9f-2d25-4ac5-afbf-e821f5c6e7d1', 'sire_details', 'Show sire details questions'),
  ('83bf35f9-fd59-4c8a-b70a-7d95a1aab2b4', '89a3622a-00c4-405b-be14-dcb31be6e4f5', '0a629f9f-2d25-4ac5-afbf-e821f5c6e7d1', 'breed_details', 'Show breed details questions'),
  ('d53b1cd4-b349-4c31-887e-c8272f29e8a6', '89a3622a-00c4-405b-be14-dcb31be6e4f5', '0a629f9f-2d25-4ac5-afbf-e821f5c6e7d1', 'tag_replacement', 'Offer replacement ear tags'),
  ('0364dbad-1341-4fe9-9bec-67ad5e020737', '89a3622a-00c4-405b-be14-dcb31be6e4f5', '0a629f9f-2d25-4ac5-afbf-e821f5c6e7d1', 'bulk_upload', 'Register cattle from a spreadsheet'),
  ('a0f1ad9f-cc23-4932-8ee5-fe80d2e6ef67', '89a3622a-00c4-405b-be14-dcb31be6e4f5', '0a629f9f-2d25-4ac5-afbf-e821f5c6e7d1', 'dna_details', 'Show DNA sample questions'),
  ('11bbe2e7-f53c-414e-a771-37070b9e87d2', '89a3622a-00c4-405b-be14-dcb31be6e4f5', '96b3fb0f-280e-416d-b745-beaef997f6eb', 'online_notification', 'Report a death online'),
  ('7c94ede0-093f-468a-92f0-c0bf1ce83d37', '89a3622a-00c4-405b-be14-dcb31be6e4f5', '96b3fb0f-280e-416d-b745-beaef997f6eb', 'collection_request', 'Request carcass collection'),
  ('b4294f63-351d-43cb-acc8-6c41ab4a4082', '0649956e-cecd-4e43-99b5-974867bf701c', '20c1fbaf-6fc7-4062-a9b2-8c2614b71490', 'holding_report', 'Example holding report'),
  ('6f10d720-8612-4058-a77f-68c340475f2a', '0649956e-cecd-4e43-99b5-974867bf701c', '20c1fbaf-6fc7-4062-a9b2-8c2614b71490', 'herd_summary', 'Example herd summary report');

-- A null flag is a group row. A null environment or role means all of them.
INSERT INTO feature_flag_statuses
  (product_id, group_id, flag_id, environment_id, role_id, activation_type, manual_enabled, activate_after, expire_at, updated_by)
SELECT p.id, g.id, f.id, e.id, r.id, v.activation_type, v.manual_enabled, v.activate_after, v.expire_at, 'system'
FROM (VALUES
  -- Cattle_Register: on everywhere except perf-test, with environment overrides and every activation type.
  ('LIS', 'Cattle_Register', NULL::text,        NULL::text,  NULL::text, 'manual',    true,          NULL::timestamptz,         NULL::timestamptz),
  ('LIS', 'Cattle_Register', NULL,              'dev',       NULL,       'manual',    true,          NULL,                      NULL),
  ('LIS', 'Cattle_Register', NULL,              'test',      NULL,       'manual',    true,          NULL,                      NULL),
  ('LIS', 'Cattle_Register', NULL,              'prod',      NULL,       'manual',    true,          NULL,                      NULL),
  ('LIS', 'Cattle_Register', NULL,              'perf-test', NULL,       'manual',    false,         NULL,                      NULL),  -- group off in one environment
  ('LIS', 'Cattle_Register', NULL,              'test',      'keeper',   'manual',    true,          NULL,                      NULL),
  ('LIS', 'Cattle_Register', 'basic_details',   NULL,        NULL,       'manual',    true,          NULL,                      NULL),  -- manual on
  ('LIS', 'Cattle_Register', 'dam_details',     NULL,        NULL,       'manual',    false,         NULL,                      NULL),  -- manual off ...
  ('LIS', 'Cattle_Register', 'dam_details',     'dev',       NULL,       'manual',    true,          NULL,                      NULL),  -- ... turned on for dev
  ('LIS', 'Cattle_Register', 'dam_details',     'test',      'keeper',   'manual',    true,          NULL,                      NULL),  -- ... and for keepers in test
  ('LIS', 'Cattle_Register', 'sire_details',    NULL,        NULL,       'scheduled', NULL,          '2026-01-01 00:00:00+00',  NULL),  -- scheduled, already active ...
  ('LIS', 'Cattle_Register', 'sire_details',    'prod',      NULL,       'manual',    false,         NULL,                      NULL),  -- ... held back in prod
  ('LIS', 'Cattle_Register', 'breed_details',   NULL,        NULL,       'scheduled', NULL,          '2099-01-01 00:00:00+00',  NULL),  -- scheduled, not active yet
  ('LIS', 'Cattle_Register', 'tag_replacement', NULL,        NULL,       'scheduled', NULL,          '2025-01-01 00:00:00+00',  '2025-12-31 00:00:00+00'),  -- scheduled window has ended
  ('LIS', 'Cattle_Register', 'bulk_upload',     NULL,        NULL,       'manual',    true,          NULL,                      '2030-12-31 00:00:00+00'),  -- manual on, until it expires
  ('LIS', 'Cattle_Register', 'dna_details',     'test',      NULL,       'manual',    true,          NULL,                      NULL),  -- set only in test, listed as off elsewhere

  -- Cattle_Death: role overrides. On for everyone, off for staff, with an extra flag for agents.
  ('LIS', 'Cattle_Death',    NULL,              NULL,        NULL,       'manual',    true,          NULL,                      NULL),
  ('LIS', 'Cattle_Death',    NULL,              NULL,        'staff',    'manual',    false,         NULL,                      NULL),  -- group off for one role
  ('LIS', 'Cattle_Death',    NULL,              NULL,        'agent',    'manual',    true,          NULL,                      NULL),
  ('LIS', 'Cattle_Death',    'online_notification', NULL,    NULL,       'manual',    true,          NULL,                      NULL),
  ('LIS', 'Cattle_Death',    'collection_request',  NULL,    NULL,       'manual',    false,         NULL,                      NULL),  -- off ...
  ('LIS', 'Cattle_Death',    'collection_request',  NULL,    'agent',    'manual',    true,          NULL,                      NULL),  -- ... except for agents

  -- Example_Reporting: a second product, on in dev and test and explicitly off in prod. It has no all-environments
  -- group row, so other environments get success false.
  ('Example', 'Example_Reporting', NULL,              'dev',       NULL,       'manual',    true,          NULL,                      NULL),
  ('Example', 'Example_Reporting', NULL,              'test',      NULL,       'manual',    true,          NULL,                      NULL),
  ('Example', 'Example_Reporting', NULL,              'prod',      NULL,       'manual',    false,         NULL,                      NULL),  -- group off in prod
  ('Example', 'Example_Reporting', 'holding_report',  'dev',       NULL,       'manual',    true,          NULL,                      NULL),
  ('Example', 'Example_Reporting', 'holding_report',  'test',      NULL,       'manual',    true,          NULL,                      NULL),
  ('Example', 'Example_Reporting', 'herd_summary',    'dev',       NULL,       'manual',    true,          NULL,                      NULL)

  -- Cattle_Movement has no status rows, so evaluating it returns success false.
) AS v (product, group_name, flag, environment, role, activation_type, manual_enabled, activate_after, expire_at)
JOIN products p ON p.name = v.product
JOIN feature_groups g ON g.name = v.group_name AND g.product_id = p.id
LEFT JOIN feature_flags f ON f.name = v.flag
LEFT JOIN environments e ON e.name = v.environment
LEFT JOIN roles r ON r.name = v.role;
