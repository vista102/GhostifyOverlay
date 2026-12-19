# Ghostify Overlay 설치 프로그램

Windows 10/11용 단일 EXE입니다. .NET Framework 4.8과 **Unity Mod Manager 0.32.5 이상이 설치된 얼불춤**을 사용합니다. 개발 대상은 **3.4.0 build 26397875(Steam 기본 브랜치)**입니다. 설치 창은 게임 DLL의 SHA256과 검증 SDK 지문을 비교해 일치/미검증 상태를 표시합니다. 별도 설치 프로그램 패키지나 추가 실행 DLL이 필요하지 않습니다.

![설치 화면](Assets/InstallerPreview.png)

실행하면 Steam의 기본·추가 라이브러리에서 게임을 찾습니다. 직접 **찾기**로 게임 폴더를 선택할 수도 있습니다. 게임을 완전히 종료하고 **설치하기 / 업데이트**를 누릅니다. 파일을 쓰는 단계에서 Windows 관리자 권한을 요청합니다.

기존 Ghostify 설정·키 색상·배치·누적 기록은 그대로 유지합니다. 변경 전 모드 전체와 Unity Mod Manager 설정은 `%LocalAppData%\GhostifyOverlay\Backups`에 보관합니다. 성공 화면의 **백업 폴더 열기**로 확인할 수 있습니다. 실패하면 이번 설치가 바꾼 파일과 모드 매니저 설정을 복원합니다. 원본 DonQuixote는 삭제하지 않고 중복 실행을 막기 위해 UMM에서 비활성화합니다. 다른 모드 설정은 유지합니다.

설치 폴더는 `Mods/Ghostify Overlay`입니다. 이전 `DonQuixoteOverlay` 폴더는 전체 백업 후 이름을 변경하며 설정·기록·중첩 백업을 유지합니다. 실패하면 원래 폴더와 UMM 설정을 복원합니다. 두 폴더가 동시에 있으면 어느 쪽도 덮어쓰지 않고 안내합니다. UMM ID는 `GhostifyOverlay`입니다. 이전 ID `DonQuixoteOverlay`로 저장된 UMM 설정은 그대로 두고, `GhostifyOverlay` 항목을 새로 만들어 활성화합니다. UMM 단축키는 새 항목에서 다시 지정해야 합니다. 게임 파일이나 Unity Mod Manager DLL은 EXE에 포함하지 않습니다. 배포 모드 14개 파일만 묶고 파일마다 SHA256을 확인합니다. 무결성 해시는 다운로드한 `SHA256SUMS.txt`와 비교할 수 있습니다. EXE에는 코드 서명 인증서가 적용되어 있지 않습니다.

## 이미지와 아이콘

사용자가 제공한 이미지를 `Assets/Mascot.png` 원본 그대로 사용했습니다. 원본 SHA256은 `C61EFFB52503C23D591518DDFEB74E95C47A664EBB252A6B06209C06E0BA69A2`입니다. 아이콘은 이 이미지의 16/24/32/48/64/128/256 크기를 담은 ICO 형식 변환입니다. 그림의 색·형태를 편집하지 않았습니다.

## 동봉된 고지

키뷰어 코드의 BSD-3-Clause 전문과 Gmarket Sans / Noto Sans KR의 라이선스를 소스 및 EXE·ZIP에 포함합니다. 파일 위치는 [출처·라이선스 목록](../THIRD-PARTY-NOTICES.md)에 있습니다. 패키징 전에 `Verify-Notices.ps1`로 원문 지문·소스 저작권 표시·출처 목록을 확인합니다. 생성한 EXE와 ZIP에는 `LICENSE.md` 정책도 동봉하며, `Verify-DistributionNotices.ps1`이 실제 내부 파일과 원본의 SHA256 및 EXE manifest를 비교합니다. 누락·중복·변경된 고지 또는 추가 의존 DLL이 있으면 빌드를 중단합니다.

## 제작과 검사

Visual Studio 2022 Build Tools의 C# compiler와 Windows .NET Framework 4.8을 사용합니다. 설치 UI는 Windows Forms이며 게임 UI는 uGUI/TMP입니다.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Installer\Build-Setup.ps1 -GameDir '게임 폴더'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Installer\Run-InstallerTests.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Installer\Run-InstallerUiTests.ps1
```

`dist/GhostifyOverlay-Setup-<버전>.exe`, 모드 ZIP, `SHA256SUMS.txt`를 생성합니다. 검사에서는 실제 InstallerEngine을 컴파일해 새 설치·업데이트·사용자 파일 보존·UMM 보존·폴더 이전 및 실패 복구·손상/누락/중복/경로 탈출 ZIP·실행 중 게임 차단 등을 55개 항목으로 확인하고, 배포 EXE 자체의 설치도 별도 임시 게임 폴더에서 실행합니다. 실제 게임 실행과 UAC 사용자 클릭은 이 자동 검사에 포함하지 않습니다.

UI 검사 38개는 실제 SetupWindow와 Windows Forms 메시지 루프를 사용합니다. 정상 종료·X·Esc 및 반복 Dispose, 글꼴 초기화 실패, 설치 중 종료 방지, 버튼 상태별 네 모서리, GDI/창 핸들과 글꼴 메모리 해제를 검사합니다. 0.2.10 배포 EXE의 실제 화면에서도 찾기·폴더 선택·취소·키보드 포커스·X·Esc·Alt+F4 종료를 확인했습니다.

글꼴·글꼴 패밀리·이미지·아이콘은 설치 창이 소유하고 한 번만 해제합니다. 컨트롤을 먼저 해제하고 글꼴과 글꼴 컬렉션, GDI 등록, 원본 메모리 순서로 정리합니다. 사용자 컴퓨터의 글꼴 설치 목록은 변경하지 않습니다.

게임을 유지하며 검사하려면 Run-InstallerTests.ps1 -SkipShippingInstall을 사용합니다. 생성된 가짜 게임 폴더에서 프로세스 감지만 대체하며 실행 중 차단과 설치 중 실행 전환은 별도로 검증합니다. 배포 EXE는 실제 프로세스 감지를 사용합니다.
