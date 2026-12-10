# AppTpv — GitHub Actions, testak eta adar-babesa

Dokumentu honek azaltzen du nola dauden antolatuta testak, CI pipeline-a eta
pushak egitean bete beharreko araua.

## 1. Testak lokalean exekutatu

```bash
cd AppTpv
dotnet test ZerbitzariaTPV.Testak/ZerbitzariaTPV.Testak.csproj
```

Testek zerbitzariaren negozio-logika estaltzen dute: autentikazioa, rolak,
karta eta izakinak, mahai-erreserbak, eskaerak, txartelak eta izakinen
murrizketa. WPF bezeroa Windows-era zuzenduta dago, beraz testak ez dira
interfaze grafikoaren gainean egiten; CI-k Windows-en konpilatzen du bezeroa.

## 2. CI pipeline-a

Bi workflow daude:

| Workflow | Abiarazlea | Zer egiten du |
|---|---|---|
| `.github/workflows/unit-tests.yml` | `push` (edozein adar) | Test unitarioak exekutatu (`Unit Tests`) |
| `.github/workflows/ci.yml` | `pull_request` (`main`, `dev`) eta eskuzkoa | `Testak (ubuntu)`: build + 66 test + estaldura; `Bezeroa WPF (Windows)`: soluzio osoa konpilatu |

Push bakoitzak test unitarioak exekutatzen ditu; PR batek, berriz, CI osoa
(testak eta WPF bezeroaren konpilazioa). Horrela ez dira testak bitan
exekutatzen push batean.

## 3. Pusha ez dadin pasa testak gainditu arte

**Garrantzitsua:** GitHub Actions ezin du push bat *atzeratu*; pusha egin
ondoren exekutatzen da. Push bat fisikoki blokeatu nahi bada, bi tresna hauek
erabili behar dira:

### 3.1 Pre-push hook-a (pusha lokalean blokeatu)

Errepositorioak `.githooks/pre-push` fitxategia dakar. Behin bakarrik aktibatu:

```bash
git config core.hooksPath .githooks
```

Ordutik aurrera `git push` bakoitzak testak exekutatuko ditu. Testek huts
eginez gero, pushak ez du aurrera egingo.

### 3.2 Adar-babesa GitHub-en (merge-a blokeatu)

> **Egoera:** konfiguratuta dago. Ruleset-aren izena **`CI berdea derrigorrezkoa`**
> da (`dev` eta `main` adarretan). Derrigorrezko checks:
> `Testak (ubuntu)` eta `Bezeroa WPF (Windows)`. Zuzeneko push-a eta merge-a
> blokeatzen dira checks berdeak ez badira. Hona hemen nola konfiguratu
> eskuz, behar izanez gero:

1. GitHub → **Settings → Branches → Add branch ruleset** (edo *Branch
   protection rule*).
2. Babestu `main` eta `dev`.
3. Aktibatu **Require a pull request before merging**.
4. Aktibatu **Require status checks to pass before merging**.
5. Gehitu derrigorrezko check-ak:
   - `Testak (ubuntu)`
   - `Bezeroa WPF (Windows)`
6. Aktibatu **Require branches to be up to date before merging**.

Horrela, PR bat ezin da mergeatu CI-a berdea ez bada. Adar babestuetan zuzeneko
push-a ere blokeatzen da; aldaketak PR bidez sartu behar dira.

## 4. Pull request fluxua

```bash
# 1. Adar berria sortu
git switch -c ci/nire-aldaketa dev

# 2. Aldaketak egin eta testak pasa
cd AppTpv
dotnet test ZerbitzariaTPV.Testak/ZerbitzariaTPV.Testak.csproj

# 3. Commit eta push (pre-push hook-ak testak berriro exekutatuko ditu)
git add .
git commit -m "ci: nire aldaketa"
git push -u origin ci/nire-aldaketa

# 4. PR sortu
gh pr create --base dev --head ci/nire-aldaketa
```

GitHub-ek PR txantiloia automatikoki beteko du (`.github/PULL_REQUEST_TEMPLATE.md`).

## 5. Testak gehitzea

- Test berriak `AppTpv/ZerbitzariaTPV.Testak/Probak/` karpetan.
- Datu-basea erabiltzen duten testek `DatuBaseaTesta` oinarrizko klasea heredatu.
- Testak elkarrekiko independenteak izan behar dira: erabiltzaile eta produktu
  izenak `Guid`-ekin sortzen dira talkak ekiditeko.
- Test guztiak datu-base berean aritzen dira, beraz paralelismoa desgaituta dago
  (`Probak/AssemblyInfo.cs`).

## 6. Emaitzak

CI-k `test-emaitzak` artefaktua igotzen du: TRX txostena eta `coverage.cobertura.xml`.
GitHub-en **Actions → exekuzioa → Artifacts** atalean deskarga daiteke.
