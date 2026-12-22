# Examples

Each `.cs` file is a standalone console program (its own `class Program`) for one article of the
[CapMonster Cloud docs](https://docs.capmonster.cloud/docs/captchas/). `index.json` maps the article to the file.

To run one: create a console project (`dotnet new console`), add the package
`dotnet add package Zennolab.CapMonsterCloud.Client`, replace `Program.cs` with the example, set the API key
in the `CAPMONSTER_API_KEY` environment variable and fill in the placeholder values.
Because every file has its own `Main`, the files are not built together; the check in
`.github/scripts/check_examples.sh` compiles each one separately against the SDK in this repository.
