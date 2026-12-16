"""JABESENGINE free inference router candidate. No network calls by default."""
from dataclasses import dataclass
from decimal import Decimal, InvalidOperation
from urllib.parse import urlsplit
import unittest
import json

@dataclass(frozen=True)
class Route:
    provider: str
    model: str
    endpoint: str
    input_price: str
    output_price: str
    approved: bool = False
    quota_remaining: int = 0

# Endpoint identities are exact, not arbitrary URLs; local services are separately configured.
ENDPOINTS = {
    "openrouter": "https://openrouter.ai/api/v1/chat/completions",
    "groq": "https://api.groq.com/openai/v1/chat/completions",
    "freellmapi-local": "http://127.0.0.1:3001/v1/chat/completions",
    "ollama-local": "http://127.0.0.1:11434/v1/chat/completions",
}
def eligible(route):
    try:
        zero = all(Decimal(v).is_finite() and Decimal(v) == 0
                   for v in (route.input_price, route.output_price))
    except (InvalidOperation, ValueError, TypeError):
        return False
    return (route.approved is True and type(route.quota_remaining) is int
            and route.quota_remaining > 0 and zero
            and ENDPOINTS.get(route.provider) == route.endpoint
            and bool(route.model) and
            (route.provider != "openrouter" or route.model.endswith(":free")))

class Retryable(Exception):
    """Only explicit rate limit/unavailability from an adapter may trigger fallback."""

def dispatch(routes, task, transport, max_attempts=3):
    # No private material or automatic execution of model output.
    if task.get("classification") != "synthetic" or not isinstance(task.get("prompt"), str):
        raise ValueError("Only synthetic benchmark inputs are admitted by this prototype")
    if not 1 <= max_attempts <= 3:
        raise ValueError("attempt bound")
    if not 1 <= len(task["prompt"]) <= 2000:
        raise ValueError("input bound")
    attempted = set()
    for route in routes:
        if not eligible(route) or (route.provider, route.model) in attempted:
            continue
        if len(attempted) >= max_attempts:
            break
        attempted.add((route.provider, route.model))
        try:
            reply = transport(route, {"model": route.model, "messages":[{"role":"user","content":task["prompt"]}], "max_tokens":128})
        except Retryable:
            continue
        if not isinstance(reply, str) or not reply.strip():
            raise ValueError("Invalid response; stop")
        return {"provider":route.provider, "model":route.model, "text":reply, "attempts":len(attempted)}
    raise RuntimeError("No approved zero-cost route succeeded")

class RouterTests(unittest.TestCase):
    def route(self, provider="openrouter", model="sample:free", **kw):
        fields=dict(provider=provider, model=model, endpoint=ENDPOINTS[provider], input_price="0", output_price="0", approved=True, quota_remaining=1)
        fields.update(kw)
        return Route(**fields)
    def task(self):
        return {"classification":"synthetic","prompt":"Return 2+2"}
    def test_zero(self): self.assertTrue(eligible(self.route()))
    def test_paid(self): self.assertFalse(eligible(self.route(output_price="0.00001")))
    def test_unknown_price(self): self.assertFalse(eligible(self.route(input_price="unknown")))
    def test_nan_price(self): self.assertFalse(eligible(self.route(input_price="NaN")))
    def test_unapproved(self): self.assertFalse(eligible(self.route(approved=False)))
    def test_no_quota(self): self.assertFalse(eligible(self.route(quota_remaining=0)))
    def test_wrong_endpoint(self): self.assertFalse(eligible(self.route(endpoint="https://example.com/v1")))
    def test_nonfree_alias(self): self.assertFalse(eligible(self.route(model="auto")))
    def test_private(self):
        with self.assertRaises(ValueError): dispatch([self.route()],{"classification":"private","prompt":"secret"},lambda *_:self.fail("called"))
    def test_failover(self):
        calls=[]
        def fake(route, payload):
            calls.append(route.provider)
            if route.provider=="openrouter": raise Retryable()
            return "4"
        result=dispatch([self.route(),self.route("groq","sample"),self.route("ollama-local","sample")],self.task(),fake)
        self.assertEqual(calls,["openrouter","groq"]); self.assertEqual(result["text"],"4")
    def test_duplicate(self):
        calls=[]
        def fake(route, payload): calls.append(route.model); raise Retryable()
        with self.assertRaises(RuntimeError): dispatch([self.route(),self.route()],self.task(),fake)
        self.assertEqual(len(calls),1)
    def test_paid_not_called(self):
        with self.assertRaises(RuntimeError): dispatch([self.route(output_price="1")],self.task(),lambda *_:self.fail("called"))
    def test_bounded(self):
        calls=[]
        def fake(route,payload): calls.append(route.model);raise Retryable()
        with self.assertRaises(RuntimeError): dispatch([self.route(model=str(i)+":free") for i in range(5)],self.task(),fake)
        self.assertEqual(len(calls),3)
    def test_fatal_no_fallback(self):
        calls=[]
        def fake(route,payload): calls.append(route.model);raise PermissionError()
        with self.assertRaises(PermissionError): dispatch([self.route(),self.route("groq","sample")],self.task(),fake)
        self.assertEqual(len(calls),1)
    def test_payload_bound(self):
        def fake(route,payload):
            self.assertEqual(payload["max_tokens"],128)
            return "4"
        self.assertEqual(dispatch([self.route()],self.task(),fake)["provider"],"openrouter")

if __name__ == "__main__":
    unittest.main(verbosity=2)
