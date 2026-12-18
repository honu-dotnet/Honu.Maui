# 0001. Record architecture decisions

- Status: Accepted
- Date: 2026-11-22

## Context

EntityFlow is a new framework. Several choices common in app frameworks (package boundaries by
layer, inheritance-based extension, static service access) are exactly what EntityFlow must avoid.
Before writing code we want the alternatives written down, so the reasoning survives and later
changes are deliberate.

## Decision

Keep Architecture Decision Records in `docs/adr/`, one Markdown file per decision, numbered
sequentially, following the template in [README.md](README.md). A record is never rewritten
after acceptance; a changed decision gets a new record that supersedes the old one.

## Consequences

- New contributors can read why the packages look the way they do.
- Records start as **Proposed** and move to **Accepted** once the first implementation confirms
  them. A record that does not survive implementation is marked **Rejected** with the reason.
