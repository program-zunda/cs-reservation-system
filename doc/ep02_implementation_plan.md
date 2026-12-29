# 第2回（ep02）実装計画：技術選び・動く土台

この文書は、動画「ASP.NET Core実践編 #2 技術選び・動く土台」と同じ状態のコードをこのリポジトリに作るための作業計画です。実装は Claude Code で行います。動画の台本・コードカード（C1〜C17）に合わせることを最優先にします。

- 作成：2026-12-30
- 対象：タグ `ep01`（README と LICENSE だけ）から、タグ `ep02` まで

---

## 1. ゴール

1. **main ブランチ**に、#3以降もそのまま使う「動く土台」を置く
   - APIの4つの層（Domain / Application / Infrastructure / Api）のソリューション
   - データベース（PostgreSQL 18）を Docker で動かす設定と、パスワードの扱い（`.env` と `.env.example`）
   - EF Core で PostgreSQL につなぐ準備と、開発中だけ起動時にマイグレーションを当てる処理（C12）
   - 画面（Vite ＋ React ＋ TypeScript）のひな形と、`/api` を API へ中継する設定（C8）
2. **ブランチ `ep02-greeting`** に、第4章の「仮のあいさつ」を置く（main にはマージしない）
   - あいさつの箱（C17）・マイグレーション（C11）・`GET /api/greeting`（C13）・画面の表示（C14）
3. `ep02-greeting` の先端に **タグ `ep02`** を付ける。タグを開けば、動画の最後（画面に「ようこそ、サロン・メタンへ」）と同じ状態になる

### ブランチとタグの関係

```
main:            ep01 ── (土台のコミット…) ──●  ← #3 はここから続ける
                                            \
ep02-greeting:                               ── (あいさつのコミット…) ──● ← タグ ep02
```

- #3 は main から続ける。あいさつのテーブル・マイグレーションは main に無いので、片付けのコミットは要らない
- ただし ep02 を動かした人のデータベースには `Greetings` テーブルとマイグレーションの履歴が残る。#3 の README に「開発用のデータを消して作り直す（`docker compose down -v`）」を書く（#3の作業で対応）

---

## 2. 作らないもの（動画と合わせるため）

- メニュー・スタッフなどの本物の箱（#3から）。C1〜C4 はメニューを例にした説明用のコードなので、**リポジトリには入れない**
- コントローラー（C2 は比較用）。API は Minimal API だけ
- `web/src/features/`（機能ごとの部品が増えた回で足す）、`web/src/components/` は空のままでよい（必要になってから）
- API の Docker 化（Docker で動かすのはデータベースだけ）
- 本物のパスワードのコミット（`.env` は必ず `.gitignore` に入れる）

---

## 3. 前提の環境

| 道具 | 版 | 確認コマンド |
|---|---|---|
| .NET SDK | 11（README の「.NET 11」に合わせる） | `dotnet --version` |
| dotnet-ef | .NET 11 に合う版 | `dotnet tool install --global dotnet-ef`（入っていれば `dotnet ef --version`） |
| Node.js | 現在の LTS | `node -v` / `npm -v` |
| Docker Desktop | 最新 | `docker compose version` |
| IDE | Rider（リポジトリのルートを開く） | — |

作業する OS は Windows。コマンドは PowerShell で動く書き方にする（台本の C15 は行の継ぎ目に `\` を使っているが、README には1行ずつのコマンドを書く）。

---

## 4. 最終的なフォルダ構成（タグ ep02 の時点）

```
cs-reservation-system/
├─ .gitignore                 # .NET・Node・.env・.idea の個人設定
├─ .env.example               # C7 見本（POSTGRES_PASSWORD=change-me）
├─ compose.yaml               # C6 データベースだけ
├─ SalonReservation.slnx      # C15（.NET 10以降は既定で .slnx。§9 参照）
├─ README.md
├─ LICENSE
├─ doc/
│   └─ ep02_implementation_plan.md   # この文書
├─ src/
│   ├─ SalonReservation.Domain/
│   │   └─ Greetings/Greeting.cs                     # ★ep02-greeting だけ（C17）
│   ├─ SalonReservation.Application/
│   │   ├─ DependencyInjection.cs                    # AddApplication()（C5）
│   │   └─ Greetings/                                # ★ep02-greeting だけ
│   │       ├─ IGreetingRepository.cs                #   読む口
│   │       ├─ GetGreeting.cs                        #   ユースケース（1クラス1つ）
│   │       └─ GreetingDto.cs
│   ├─ SalonReservation.Infrastructure/
│   │   ├─ DependencyInjection.cs                    # AddInfrastructure(configuration)（C5）
│   │   ├─ Persistence/ReservationDbContext.cs
│   │   ├─ Persistence/Configurations/GreetingConfiguration.cs  # ★（最初のデータもここ）
│   │   ├─ Greetings/GreetingRepository.cs           # ★読む口の中身
│   │   └─ Migrations/                               # ★AddGreeting（C11）
│   └─ SalonReservation.Api/
│       ├─ Program.cs                                # C5・C12・エンドポイントの登録
│       ├─ Endpoints/GreetingEndpoints.cs            # ★薄い入り口（C13）
│       ├─ Properties/launchSettings.json            # http://localhost:5080
│       ├─ appsettings.json
│       └─ appsettings.Development.json
└─ web/                        # C16 Vite + React + TypeScript
    ├─ vite.config.ts          # C8 /api → http://localhost:5080
    └─ src/
        ├─ main.tsx / App.tsx  # App は HomePage を出すだけ
        ├─ pages/HomePage.tsx  # main：見出しだけ ／ ★ep02-greeting：C14 の表示
        ├─ api/                # main：空（.gitkeep）／ ★greeting.ts（C14）
        └─ components/         # 空（.gitkeep）。必要になってから
```

★ は `ep02-greeting` ブランチだけにあるファイル。

### 層の決まり（シリーズ共通）

- 参照の向きは外から内だけ：Application → Domain、Infrastructure → Application、Api → Application と Infrastructure。**逆向きの参照は足さない**
- エンドポイントは薄くし、機能ごとのファイルにまとめる（例：`GreetingEndpoints.cs`、#3 なら `MenuEndpoints.cs`）
- ユースケースは1クラスに1つ（例：`GetGreeting`、#3 なら `ListMenus`）。お店のルールは Domain に置く
- データベースを読み書きするコードは Infrastructure に閉じ込める。Application は「読む口」（interface）だけを持つ

---

## 5. 作業手順（main ブランチ）

各ステップの最後に「確認」を実行し、通ったらコミットする。コミットの単位は下の見出しの単位を目安にする。

### M1. .gitignore を足す

- `dotnet new gitignore` で .NET 用を作り、Node 用（`node_modules/`、`dist/`）、`.env`、`.idea/` の個人設定（`workspace.xml` など）を足す
- `.env` が無視されることを必ず確認する
- 確認：`git check-ignore .env` で `.env` と出る

### M2. ソリューションと4つのプロジェクト（C15）

台本 C15 のとおりに作る（名前・フォルダは変えない）。

```powershell
dotnet new sln -n SalonReservation
dotnet new classlib -n SalonReservation.Domain         -o src/SalonReservation.Domain
dotnet new classlib -n SalonReservation.Application    -o src/SalonReservation.Application
dotnet new classlib -n SalonReservation.Infrastructure -o src/SalonReservation.Infrastructure
dotnet new web      -n SalonReservation.Api            -o src/SalonReservation.Api
dotnet sln add src/SalonReservation.Domain/SalonReservation.Domain.csproj src/SalonReservation.Application/SalonReservation.Application.csproj src/SalonReservation.Infrastructure/SalonReservation.Infrastructure.csproj src/SalonReservation.Api/SalonReservation.Api.csproj
dotnet add src/SalonReservation.Application    reference src/SalonReservation.Domain/SalonReservation.Domain.csproj
dotnet add src/SalonReservation.Infrastructure reference src/SalonReservation.Application/SalonReservation.Application.csproj
dotnet add src/SalonReservation.Api            reference src/SalonReservation.Application/SalonReservation.Application.csproj src/SalonReservation.Infrastructure/SalonReservation.Infrastructure.csproj
```

- classlib が作る `Class1.cs` は消す
- 4つとも `TargetFramework` が `net11.0`、`Nullable` と `ImplicitUsings` が有効になっていることを確かめる
- `dotnet new web` が作る `app.MapGet("/", () => "Hello World!");` は消す（main では API の入り口はまだ無い）
- 確認：`dotnet build` が警告なしで通る。参照が上の向きだけになっている（`dotnet list src/<各プロジェクト> reference`）

### M3. API のポートを 5080 にする

- `src/SalonReservation.Api/Properties/launchSettings.json` の http プロファイルを `http://localhost:5080` にする（C8 の proxy 先と合わせる）
- https プロファイルは消すか、既定を http にする（開発中は http で、画面の中継と合わせる）
- 確認：`dotnet run --project src/SalonReservation.Api` で `Now listening on: http://localhost:5080` と出る

### M4. データベース（C6・C7）

`compose.yaml`（台本 C6 のまま）：

```yaml
services:
  db:
    image: postgres:18
    ports:
      - "5432:5432"
    environment:
      POSTGRES_DB: salon
      POSTGRES_USER: salon
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD}
    volumes:
      - db-data:/var/lib/postgresql

volumes:
  db-data:
```

- **置き場所は `/var/lib/postgresql`**（PostgreSQL 18 の公式イメージ。古い記事の `/var/lib/postgresql/data` にすると起動時のチェックで止まる。動画とショート#5の題材なので、ここは絶対に変えない）
- `.env.example`：`POSTGRES_PASSWORD=change-me`（中身は書かない見本）
- 自分用の `.env` は `.env.example` をコピーして作る。**コミットしない**
- 確認：`docker compose up -d` → `docker compose ps` で `db` が running。`docker compose logs db` にエラーが無い

### M5. EF Core と依存性の注入（C5）

パッケージ（版は .NET 11 に合うものを選ぶ）：

| プロジェクト | パッケージ |
|---|---|
| Infrastructure | `Npgsql.EntityFrameworkCore.PostgreSQL` |
| Api | `Microsoft.EntityFrameworkCore.Design`（`dotnet ef` の起動側に要る） |

コード：

- `Infrastructure/Persistence/ReservationDbContext.cs`：`DbContext` を継承。main では `DbSet` はまだ無い。`OnModelCreating` で `ApplyConfigurationsFromAssembly` しておく（#3以降の設定クラスを置くだけで効くように）
- `Infrastructure/DependencyInjection.cs`：`AddInfrastructure(this IServiceCollection services, IConfiguration configuration)`。接続文字列 `Reservation` で `AddDbContext<ReservationDbContext>(o => o.UseNpgsql(...))`
- `Application/DependencyInjection.cs`：`AddApplication(this IServiceCollection services)`。main では中身は空（#3 からユースケースを登録する）
- `Api/Program.cs`：C5 の2行

```csharp
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
```

接続文字列（パスワードをコミットしないため）：

- `appsettings.json` には接続文字列を書かない
- 開発中は **user-secrets** に入れる。Api プロジェクトで `dotnet user-secrets init` を実行し（`UserSecretsId` が csproj に入る）、README に次の手順を書く

```powershell
dotnet user-secrets set "ConnectionStrings:Reservation" "Host=localhost;Port=5432;Database=salon;Username=salon;Password=<.env と同じ値>" --project src/SalonReservation.Api
```

- 接続文字列が無いときは、起動時に「user-secrets に `ConnectionStrings:Reservation` を設定してください」と分かるメッセージで止める（黙って失敗させない）
- 確認：`dotnet build` が通る

### M6. 開発中だけマイグレーションを当てる（C12）

`Api/Program.cs`（台本 C12 のまま）：

```csharp
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ReservationDbContext>();
    await db.Database.MigrateAsync();
}
```

- 本番では起動とは別に当てる方針（動画でそう言っている）。コメントで一言残す
- 確認：DB を起動した状態で `dotnet run` が例外なく起動する（main ではマイグレーションが無いので、何も当てずに起動するのが正しい。§9 の EF Core の注意も確認）

### M7. 画面のひな形（C16・C8）

```powershell
npm create vite@latest web -- --template react-ts
cd web
npm install
```

- `web/vite.config.ts` に C8 の proxy を足す

```ts
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': 'http://localhost:5080',
    },
  },
})
```

- ひな形のサンプル（カウンター・ロゴ・`App.css` の飾りなど）は片付ける
- `web/src/pages/HomePage.tsx`：見出し「サロン・メタン」だけを出す。`App.tsx` は `HomePage` を出すだけ
- `web/src/api/` と `web/src/components/` は空フォルダ（`.gitkeep`）
- 確認：`npm run dev` → ブラウザで `http://localhost:5173` に「サロン・メタン」。`npm run build` と `npm run lint` が通る

### M8. README を #2 に合わせる

- 「各回とタグ」の #2 の行を `ep02` にする（動画URLは公開後に埋める欄のまま）
- 「今の状態」を #2 に書き換える。main とタグ `ep02` の違い（あいさつはタグ `ep02` だけ）を一言書く
- **動かし方**を足す（PowerShell で1行ずつ）
  1. `.env.example` をコピーして `.env` を作り、パスワードを決める
  2. `docker compose up -d`
  3. user-secrets に接続文字列を入れる（M5 のコマンド）
  4. `dotnet run --project src/SalonReservation.Api`（http://localhost:5080）
  5. 別のターミナルで `cd web` → `npm install` → `npm run dev`（http://localhost:5173）
- 「使う予定の技術」を「使っている技術」にして、選んだ理由を1行ずつ（画面＝SPA・React＋TypeScript／API＝C#・Minimal API／DB＝PostgreSQL、重なる予約をDBで止められる。#4で使う）。優劣を言い切らない書き方にする
- 確認：README のコマンドを上から順に実行して、M7 の画面まで出る

---

## 6. 作業手順（ブランチ ep02-greeting）

main の M8 まで終わったら `git switch -c ep02-greeting` で作る。

### G1. あいさつの箱（C17）と最初のデータ

- `Domain/Greetings/Greeting.cs`（台本 C17 のまま）

```csharp
public class Greeting
{
    public int Id { get; set; }
    public required string Message { get; set; }
}
```

- `ReservationDbContext` に `DbSet<Greeting> Greetings`
- `Infrastructure/Persistence/Configurations/GreetingConfiguration.cs`：最初のデータ `Id = 1, Message = "ようこそ、サロン・メタンへ"` を `HasData` で入れる（マイグレーションと一緒に入る）
- テーブル名は `Greetings`（§1 の #3 向けの注意と合わせる）

### G2. マイグレーション（C11）

```powershell
dotnet ef migrations add AddGreeting --project src/SalonReservation.Infrastructure --startup-project src/SalonReservation.Api
```

- 出力先は `Infrastructure/Migrations/`
- 確認：生成されたマイグレーションに `Greetings` テーブルの作成と1行の挿入が入っている。DB が止まっていても書き出せる（台本で「書き出すだけならつながらない」と言っている）

### G3. 読む口・ユースケース・入り口（C13）

- `Application/Greetings/IGreetingRepository.cs`：`Task<Greeting?> GetAsync(CancellationToken ct)`（読む口だけ）
- `Application/Greetings/GreetingDto.cs`：`record GreetingDto(string Message)`
- `Application/Greetings/GetGreeting.cs`：ユースケース。読む口から1件読み、`GreetingDto` にして返す（無ければ null）
- `Application/DependencyInjection.cs` に `GetGreeting` を登録
- `Infrastructure/Greetings/GreetingRepository.cs`：EF Core で読む中身。`AddInfrastructure` に登録
- `Api/Endpoints/GreetingEndpoints.cs`：

```csharp
public static class GreetingEndpoints
{
    public static IEndpointRouteBuilder MapGreetingEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/greeting", async (GetGreeting useCase, CancellationToken ct) =>
            await useCase.ExecuteAsync(ct) is { } greeting
                ? Results.Ok(greeting)
                : Results.NotFound());
        return app;
    }
}
```

- `Program.cs` で `app.MapGreetingEndpoints();`
- 返る JSON は C13 と同じ `{ "message": "ようこそ、サロン・メタンへ" }`（ASP.NET Core の既定で camelCase になる）
- 確認：DB を起動して `dotnet run` → 起動時にマイグレーションが当たる → `curl http://localhost:5080/api/greeting` が C13 と同じ JSON

### G4. 画面（C14）

- `web/src/api/greeting.ts`（台本 C14 のまま）

```ts
export type Greeting = { message: string };
export const getGreeting = (): Promise<Greeting> =>
  fetch('/api/greeting').then(r => r.json());
```

- `web/src/pages/HomePage.tsx`：C14 の `useState` と `useEffect` で `getGreeting()` を呼び、`greeting?.message` を出す。画面は通信の関数を呼んで出すだけ（fetch を画面に直接書かない）
- 確認：API と `npm run dev` を両方起動し、`http://localhost:5173` に「ようこそ、サロン・メタンへ」。`npm run build` と `npm run lint` が通る

### G5. 止めても消えないことを確かめる

- `docker compose down` → `docker compose up -d` → もう一度画面を開いて、あいさつが出る（名前付きの置き場所 `db-data` のおかげ。動画の第4章の確認と同じ）

### G6. README（ブランチ側）とタグ

- ブランチ側の README の「今の状態」に「このタグは仮のあいさつを含む。#3 は main から続ける」と書く
- `git tag ep02`（ep02-greeting の先端）
- `git push origin main ep02-greeting ep02`

---

## 7. 動画のコードカードとファイルの対応

| カード | 内容 | 置く場所 | ブランチ |
|---|---|---|---|
| C1・C2・C3・C4 | メニューの例（Minimal API／コントローラー／読む口／中身） | 入れない（説明用） | — |
| C5 | AddApplication / AddInfrastructure | `Api/Program.cs` | main |
| C6 | compose.yaml | `compose.yaml` | main |
| C7 | .env.example と .gitignore | ルート | main |
| C8 | vite.config.ts の proxy | `web/vite.config.ts` | main |
| C11 | マイグレーションのコマンド | `Infrastructure/Migrations/` | ep02-greeting |
| C12 | 開発中だけ MigrateAsync | `Api/Program.cs` | main |
| C13 | `{ "message": … }` | `Api/Endpoints/GreetingEndpoints.cs` ほか | ep02-greeting |
| C14 | `api/greeting.ts`・`pages/HomePage.tsx` | `web/src/` | ep02-greeting |
| C15 | ソリューションと4つのプロジェクト | `src/` | main |
| C16 | Vite のひな形 | `web/` | main |
| C17 | Greeting の箱 | `Domain/Greetings/Greeting.cs` | ep02-greeting |

動画に出したコードと、実際のコードの書き方が違ってしまった場合は、勝手に直さずに違いをこの文書の §10 に書いて報告する（概要欄や固定コメントで補足するため）。

---

## 8. 全体の確認（タグを付ける前）

- [ ] `dotnet build` が警告なし
- [ ] 参照の向きが外から内だけ
- [ ] `git ls-files` に `.env`・`bin/`・`obj/`・`node_modules/`・`dist/` が無い。パスワードの本物の値がどこにも無い（`git grep -i password` で `.env.example` と `${POSTGRES_PASSWORD}` 以外が出ない）
- [ ] README の手順だけで、まっさらな状態から画面に「ようこそ、サロン・メタンへ」が出る（`docker compose down -v` で消してから試す）
- [ ] main をチェックアウトすると、あいさつのファイル・マイグレーションが無く、ビルドと起動が通る
- [ ] タグ `ep02` が `ep02-greeting` の先端を指している

---

## 9. 確かめながら進めること（未確定）

- **ソリューションの形式**：.NET 10 以降の `dotnet new sln` は既定で `.slnx` を作る（台本の事実確認メモでも要確認としている）。実際に作られた形式をそのまま使い、README とこの文書のファイル名を合わせる。Rider で開けることも確かめる
- **パッケージの版**：シリーズ計画では .NET 11・EF Core 11・`Npgsql.EntityFrameworkCore.PostgreSQL` 11.0.0 と決めている。`Microsoft.EntityFrameworkCore.Design`・`dotnet-ef` も 11 系にそろえる（プレビュー版は使わない）
- **EF Core の「モデルに変更があるのにマイグレーションが無い」警告**：EF Core 9 以降は、モデルとマイグレーションがずれていると `MigrateAsync` で例外になる。main（DbSet なし・マイグレーションなし）で起動が通るか M6 で必ず確かめる。通らない場合は、空のモデルのまま最初のマイグレーションを作るかどうかを決める前に報告する
- **Vite の版とテンプレート**：`npm create vite@latest` の質問（フレームワークの選び直しなど）が出た場合は、React ＋ TypeScript を選ぶ。ひな形の構成が上と違えば合わせて直す

---

## 10. 作業の記録（Claude Code が書き足す）

- （実装中に決めたこと・動画との違い・確認した版などを日付つきで書く）

### 2026-12-30

- **ブランチ**：M1〜M8 は `feature/ep2` のまま進める。あいさつの処理（G1〜G6）だけ `ep02-greeting` に切り替える（ユーザー決定）
- **ソリューション**：`dotnet new sln` は `.slnx`（`SalonReservation.slnx`）を作った。そのまま使う
- **環境**：.NET SDK 11.0.101（arm64）、PostgreSQL は `postgres:18`（18.7）で起動を確認。`dotnet-ef` は G2 の前に 11.0.1 へ上げた（`dotnet tool update --global dotnet-ef --version 11.0.1`。Design パッケージと同じ版）
- **パッケージの版**：`Npgsql.EntityFrameworkCore.PostgreSQL` 11.0.0、`Microsoft.EntityFrameworkCore.Design` 11.0.1（どちらも安定版）。`Application` の `AddApplication` が使う `IServiceCollection` は、.NET 11 の SDK では明示の参照なしで使える（足すと NU1510 の警告）ので、パッケージは足していない
- **launchSettings**：https プロファイルを外し、`launchBrowser` も `false` にした（API に `/` が無く、起動のたびに 404 の画面が開くため。計画に無い小さな追加）
- **`dotnet ef` と user-secrets**：`dotnet ef` は `Program.cs` を動かして DbContext を作るので、接続文字列（user-secrets）が無いと `AddInfrastructure` で止まる。G2 の前に README の手順で user-secrets を設定しておく（DB が止まっていても書き出せる）
- **動画 C12 との違い（M6）**：§9 の注意のとおり、マイグレーションが 0 件の `main` で `MigrateAsync()` を呼ぶと `MigrationsNotFound` の例外で起動しなかった。ユーザーの判断で、`Program.cs` を次の形にした。C12 の `MigrateAsync` の前に条件が 1 つ増えているので、概要欄や固定コメントで補足する
  ```csharp
  if (db.Database.GetMigrations().Any())
  {
      await db.Database.MigrateAsync();
  }
  ```
  `ep02-greeting` では `AddGreeting` ができるので、この条件は常に真になり、動画と同じ動きになる
- **起動時の警告**：`main`（設定クラスが 0 件）では `No instantiatable types implementing IEntityTypeConfiguration` の警告が出る。`GreetingConfiguration` が入る `ep02-greeting` では出ない。動作には影響しない
- **ブランチ名**：あいさつのブランチは、計画の `ep02-greeting` ではなく `feature/ep02-greeting`（ユーザーが作成）。タグ `ep02` はこのブランチの先端に付ける
- **マイグレーションのクラス名（動画 C11 との違いの可能性）**：EF Core 11.0.1 の `dotnet ef migrations add AddGreeting` は、ファイル名が `20261229173317_AddGreeting.cs` なのに、クラス名を `_20261229173317_AddGreeting`（タイムスタンプ付き）で生成した。マイグレーションの ID は `[Migration("20261229173317_AddGreeting")]` の属性で決まるので動作に影響はない。手では直していない。動画の画面でクラス名が見える場合は補足する（EF Core 11 の仕様かどうかは未確認）
- **G2 の確認**：生成されたマイグレーションに `Greetings` テーブルの作成と 1 行の挿入が入っている。`dotnet ef` は接続文字列（user-secrets）が無いと `AddInfrastructure` で止まるが、DB が止まっていても書き出せる想定（DB は起動したまま実行したので、止めた状態では未確認）
- **G3 の確認**：DB を起動して `dotnet run` → 起動時に `AddGreeting` が当たり、`GET /api/greeting` が 200 で `{"message":"ようこそ、サロン・メタンへ"}` を返す。Vite（5173）経由でも同じ JSON が返る
- **G4 の確認**：`npm run build`（型チェック込み）と `npm run lint` が通る。ブラウザでの見出しの目視は、この環境にブラウザが無いため未確認
- **G5 の確認**：`docker compose down`（`-v` なし）→ `docker compose up -d` のあとも、`Greetings` の 1 行とマイグレーション履歴が残っている（名前付きの置き場所 `db-data` のおかげ）
- **画面のコード**：`verbatimModuleSyntax` が有効なので、`HomePage.tsx` の import は `import { getGreeting, type Greeting } from '../api/greeting.ts'` と `type` を付けた。C14 の本文と違う場合は補足する
