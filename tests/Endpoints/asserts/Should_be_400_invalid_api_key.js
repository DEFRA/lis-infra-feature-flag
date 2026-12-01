client.test("Should be 400 Bad Request", () => {
    client.assert(response.status === 400, "HTTP Response status code is not 400");
});

client.test("Error code is invalid_api_key", () => {
    var code = response.body.error && response.body.error.code;
    client.assert(code === "invalid_api_key", "Expected error.code 'invalid_api_key' but received '" + code + "'");
});
