import argparse
import json
from . import passive_status, read_har

def main():
    p = argparse.ArgumentParser(description="Local opt-in API metadata lab (no network)")
    p.add_argument("--har", help="Local, authorized, pre-sanitized HAR")
    p.add_argument("--origin", help="Exact authorized origin, no path")
    p.add_argument("--route", action="append", default=[], help="Explicit GET route or template")
    p.add_argument("--authorized", action="store_true", help="Attest ownership or explicit authorization")
    args = p.parse_args()
    if args.har:
        if not args.authorized or not args.origin or not args.route:
            p.error("--har requires --authorized, --origin and at least one --route")
        try:
            output = read_har(args.har, origin=args.origin, routes=args.route)
        except (ValueError, OSError, RecursionError):
            p.error("Unable to inspect HAR within lab scope; check format, size and allowed routes")
    else:
        if args.origin or args.route or args.authorized:
            p.error("HAR options require --har")
        output = passive_status()
    print(json.dumps(output, indent=2, ensure_ascii=False))

if __name__ == "__main__":
    main()
