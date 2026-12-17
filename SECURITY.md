# Security

CritterCards is a reference project, not a product. It shows how a trading-card shop's in-store system can be built on the JasperFx Critter Stack, and its host has only ever run under its specs. It has no authentication, no deployment and no production data. Don't run it where anyone else can reach it.

## Supported versions

Only `main` is supported. The [releases](https://github.com/erikshafer/CritterCards/releases) mark versions of the project and get no fixes of their own, and there are no packages.

## Reporting a vulnerability

Report a vulnerability privately, through GitHub's private vulnerability reporting: open the repository's **Security** tab and choose **Report a vulnerability**. Please don't open a public issue for it.

A report is most useful when it says which file or endpoint is affected, how to reproduce it, and what an attacker could do with it.

A vulnerability in a dependency, such as Marten, Wolverine, Alba, Bobcat, TUnit or Testcontainers, belongs with that project. If it affects CritterCards through a pinned version, a report here is welcome too, so the pin can move. Pins live in [`Directory.Packages.props`](Directory.Packages.props).
