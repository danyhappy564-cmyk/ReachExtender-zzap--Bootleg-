<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** Mattdokn
- **Original Repository:** Reach Extender
- **Original Link:** https://hub.sp-tarkov.com/files/file/1758-reach-extender/
- **License:** MIT
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## 변경 이력

전체 변경 이력 2개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

# ReachExtender

루팅·문 상호작용 거리를 늘려 주는 클라이언트 모드입니다. 조준이 살짝 빗나가도 집히고, 바닥 아래로 파묻힌 아이템도 정한 거리까지 주울 수 있습니다.

현재 기준 **SPT 5.0**.

SPT 4.1을 쓰시면 [이전 판(4.1)](https://github.com/danyhappy564-cmyk/ReachExtender-zzap--Bootleg-/releases/tag/4.1)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/ReachExtender-zzap--Bootleg-/tree/refs/heads/4.1)에 있습니다.

> **원작자 · 원본**
> **Mattdokn** — https://hub.sp-tarkov.com/files/file/1758-reach-extender/
>
> 이 저장소는 위 원작의 **포크**입니다. 기능은 원작과 같습니다.

![Sphere casting](Reach%20Extender%20Sphere%20Casting.gif)

## 설정 (F12)

| 항목 | 기본값 | 범위 | 뜻 |
|---|---|---|---|
| Loot/Container Interaction Distance | 2.0 | 0~20 | 아이템·상자에 손이 닿는 거리(게임 기본 1.3) |
| Door Interaction Distance | 1.0 | 0~5 | 문에 손이 닿는 거리 |
| How far to reach below floors to loot | 0.75 | 0~5 | 바닥 아래 아이템을 줍는 깊이(0 = 끄기) |
| Sphere Cast Radius | 0.1 | 0~2 | 조준이 빗나가도 봐주는 폭(0 = 끄기) |
| Show debug sphere | 꺼짐 | | 위 폭을 화면에 공으로 보여 줍니다 |

레이드 중에 바꿔도 바로 적용됩니다.

## 설치

릴리즈의 `ReachExtender-2.0.0.zip`을 SPT 폴더에 풀어 주세요.

| 파일 | 위치 |
|---|---|
| `ReachExtender.dll` | `BepInEx/plugins/` |

## 빌드

```
dotnet build ReachExtender/ReachExtender.csproj -c Release
```

`release/ReachExtender-<버전>.zip`이 만들어집니다. 게임 설치 없이 빌드됩니다.
