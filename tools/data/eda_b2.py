"""Summarize the Coffee Sales CSV exports without printing card identifiers."""
from argparse import ArgumentParser
from collections import Counter
from csv import DictReader
from datetime import datetime
from decimal import Decimal, InvalidOperation
from pathlib import Path
from unicodedata import normalize


def menu_name(value):
    return " ".join(normalize("NFC", value).split())


def valid_money(value):
    try:
        amount = Decimal(value)
        return amount.is_finite() and amount > 0
    except InvalidOperation:
        return False


def summarize(path):
    with path.open(encoding="utf-8-sig", newline="") as source:
        reader = DictReader(source)
        columns = tuple(reader.fieldnames or ())
        mandatory = {"datetime", "cash_type", "money", "coffee_name"}
        if not mandatory.issubset(columns):
            raise ValueError(f"{path.name}: missing {', '.join(sorted(mandatory - set(columns)))}")
        rows = list(reader)

    counts = Counter()
    methods = Counter()
    missing_cards = Counter()
    display_names = {}
    timestamps = []
    cards = set()
    exact_rows = set()
    transaction_keys = Counter()
    anomalies = Counter()
    for row in rows:
        name = menu_name(row["coffee_name"] or "")
        method = (row["cash_type"] or "").strip().casefold()
        card = (row.get("card") or "").strip()
        exact_rows.add(tuple(row[column] for column in columns))
        methods[method] += 1
        if name:
            key = name.casefold()
            display_names.setdefault(key, name)
            counts[key] += 1
        else:
            anomalies["missing product"] += 1
        if card:
            cards.add(card)
        else:
            missing_cards[method] += 1
        if not valid_money((row["money"] or "").strip()):
            anomalies["invalid money"] += 1
        try:
            timestamp = datetime.fromisoformat((row["datetime"] or "").strip())
        except ValueError:
            anomalies["invalid timestamp"] += 1
            continue
        timestamps.append(timestamp)
        transaction_keys[timestamp, method, card, name.casefold()] += 1

    print(f"## {path.name}")
    print(f"Columns: {', '.join(columns)}")
    print(f"Rows: {len(rows)} | Products: {len(counts)}")
    if timestamps:
        print(f"Source time range: {min(timestamps).isoformat()} to {max(timestamps).isoformat()}")
    print("Payment counts:", dict(sorted(methods.items())))
    print("Rows without card:", dict(sorted(missing_cards.items())))
    print(f"Distinct nonempty card identifiers: {len(cards)}")
    print(f"Exact duplicate rows beyond first occurrence: {len(rows) - len(exact_rows)}")
    print(f"Repeated keys without money: {sum(count - 1 for count in transaction_keys.values())}")
    print("Validation issues:", dict(sorted(anomalies.items())))
    print("| Product | Transactions |")
    print("|---|---:|")
    for key, count in sorted(counts.items(), key=lambda item: (-item[1], item[0])):
        print(f"| {display_names[key]} | {count} |")
    print()
    return set(counts)


def main():
    parser = ArgumentParser(description=__doc__)
    parser.add_argument("files", type=Path, nargs="+")
    args = parser.parse_args()
    sets = [summarize(path) for path in args.files]
    print(f"Distinct products across files: {len(set.union(*sets))}")
    print(f"Products common to all files: {len(set.intersection(*sets))}")


if __name__ == "__main__":
    main()
