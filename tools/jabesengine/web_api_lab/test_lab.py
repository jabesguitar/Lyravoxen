import json
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch
from . import draft_from_har, read_har, passive_status, MAX_BYTES, MAX_ENTRIES

ORIGIN = "https://my-app.example.test"
ROUTES = ["/api/items/{id}", "/api/catalog"]

def row(url, method="GET", status=200, mime="application/json"):
    return {
        "request": {"url": url, "method": method,
                    "headers": [{"name": "Authorization", "value": "SYNTHETIC_SECRET"}],
                    "cookies": [{"name": "session", "value": "COOKIE_SECRET"}],
                    "postData": {"text": "REQUEST_BODY"}},
        "response": {"status": status, "headers": [{"name": "Set-Cookie", "value": "OTHER_SECRET"}],
                     "content": {"mimeType": mime, "text": "RESPONSE_BODY"}},
    }

def doc(*entries):
    return {"log": {"entries": list(entries)}}

def draft(*entries, routes=ROUTES, origin=ORIGIN):
    return draft_from_har(doc(*entries), origin=origin, routes=routes)

class LabTests(unittest.TestCase):
    def test_metadata_only(self):
        output = draft(row(ORIGIN + "/api/items/PRIVATE_ID?token=QUERY_SECRET"))
        encoded = json.dumps(output)
        self.assertIn("/api/items/{id}", output["paths"])
        for secret in ("PRIVATE_ID", "QUERY_SECRET", "SYNTHETIC_SECRET", "COOKIE_SECRET",
                       "OTHER_SECRET", "REQUEST_BODY", "RESPONSE_BODY", ORIGIN):
            self.assertNotIn(secret, encoded)
        self.assertTrue(output["x-jabesengine-review-required"])

    def test_dedup_and_order(self):
        output = draft(row(ORIGIN+"/api/catalog", status=201), row(ORIGIN+"/api/catalog"),
                       row(ORIGIN+"/api/catalog"), row(ORIGIN+"/api/items/7"))
        self.assertEqual(list(output["paths"]), sorted(ROUTES))
        self.assertEqual(list(output["paths"]["/api/catalog"]["get"]["responses"]), ["200", "201"])

    def test_cross_origin_and_ports(self):
        self.assertEqual(draft(row(ORIGIN+".evil.test/api/catalog"),
                               row(ORIGIN+":444/api/catalog"),
                               row("http://my-app.example.test/api/catalog"))["paths"], {})

    def test_non_get_and_failed(self):
        self.assertEqual(draft(row(ORIGIN+"/api/catalog", "POST"),
                               row(ORIGIN+"/api/catalog", "DELETE"),
                               row(ORIGIN+"/api/catalog", status=403),
                               row(ORIGIN+"/api/catalog", status=429))["paths"], {})

    def test_unlisted_and_non_json(self):
        self.assertEqual(draft(row(ORIGIN+"/api/unlisted"),
                               row(ORIGIN+"/api/catalog", mime="text/html"))["paths"], {})

    def test_ambiguous_route(self):
        self.assertEqual(draft(row(ORIGIN+"/api/catalog"),
                               routes=["/api/catalog", "/api/{name}"])["paths"], {})

    def test_invalid_credentials_traversal_encoding(self):
        self.assertEqual(draft(row("https://x:y@my-app.example.test/api/catalog"),
                               row(ORIGIN+"/api/../api/catalog"),
                               row(ORIGIN+"/api/%63atalog"))["paths"], {})

    def test_invalid_scope(self):
        for origin, routes in ((ORIGIN+"/api", ROUTES), (ORIGIN, []),
                               (ORIGIN, ["/api/{id}/{id}"]), (ORIGIN, ["/api/../x"])):
            with self.subTest(origin=origin,routes=routes), self.assertRaises(ValueError):
                draft(origin=origin, routes=routes)

    def test_bounds(self):
        with self.assertRaises(ValueError):
            draft_from_har({"log":{"entries":[None]*(MAX_ENTRIES+1)}}, origin=ORIGIN, routes=ROUTES)
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder)/"oversized.har"
            path.write_bytes(b"x"*(MAX_BYTES+1))
            with self.assertRaises(ValueError):
                read_har(path, origin=ORIGIN, routes=ROUTES)

    def test_passive_status_no_execution(self):
        with patch("web_api_lab.shutil.which", return_value=None):
            result = passive_status()
        self.assertFalse(result["execution_verified"])
        self.assertFalse(result["automatic_network"])
        self.assertFalse(result["automatic_install"])
        self.assertFalse(result["catalog"]["enabled_by_default"])

    def test_localhost(self):
        data = draft(row("http://localhost:8080/api/catalog"), origin="http://localhost:8080")
        self.assertIn("/api/catalog", data["paths"])

if __name__ == "__main__":
    unittest.main()
