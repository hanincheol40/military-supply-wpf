# military-supply-wpf

군수품 보급·개인장비 관리 WPF 프로그램입니다.
LIG The SSEN 임베디드 SW 스쿨 5기의 WPF 팀 실습 프로젝트입니다. 예제 데이터는 모두 가상입니다.

## 기본 사항
| 구분 | 내용 |
|---|---|
| 개발 인원 | 4명 |
| 개발 언어·화면 기술 | C# 기반 WPF (MVVM 실습) |
| 저장 | 로컬 JSON 파일, XLSX 가져오기, 내보내기 |

## 팀원
| <img src="https://github.com/Hanyangsaja.png" width="80"> | <img src="https://github.com/hanincheol40.png" width="80"> | <img src="https://github.com/se71nny.png" width="80"> | <img src="https://github.com/bluebell0127.png" width="80"> |
|:---:|:---:|:---:|:---:|
| [Hanyangsaja](https://github.com/Hanyangsaja) | [hanincheol40](https://github.com/hanincheol40) | [se71nny](https://github.com/se71nny) | [bluebell0127](https://github.com/bluebell0127) |
| View | ViewModel·데이터·서비스 | 디자인 | 자동 테스트 |

## 역할 분배
| 담당 | 역할 | 주요 작업 |
|---|---|---|
| [Hanyangsaja](https://github.com/Hanyangsaja) | View 구조·화면 상호작용 | 메뉴와 화면 배치, 목록·입력 폼, 병사·장비 표시, 드래그 앤 드롭 입력 처리 |
| [hanincheol40](https://github.com/hanincheol40) | ViewModel·데이터·업무 처리 서비스 | 데이터 바인딩, ICommand, 선택·검색·필터 상태, 지급 단계와 장비 투명도 연결. 데이터 모델, JSON 저장·조회, 재고 검증, 지급·반납·보급 요청 처리, XLSX 가져오기·내보내기 |
| [se71nny](https://github.com/se71nny) | 공통 디자인·화면 크기 대응 | 색상·글씨체·굵기, 공통 스타일·템플릿, 상태색, 창 크기 변경 시 배치·스크롤 검증 |
| [bluebell0127](https://github.com/bluebell0127) | 자동 테스트 | 병사·재고 관리, 지급·반납 및 보급 요청, XLSX 가져오기·내보내기 자동 검증 |

## 실행 방법

Windows와 .NET 11 SDK가 필요합니다. Visual Studio 2026을 쓰는 경우 `MilitarySupply.slnx`를 열고 `MilitarySupply`를 시작 프로젝트로 선택한 뒤 F5를 누릅니다. 터미널에서는 저장소 폴더에서 다음 명령을 실행합니다.

```powershell
dotnet run --project MilitarySupply.csproj
```

처음 실행하면 실행 파일 옆 `Data/data.json`에 데모 데이터가 저장됩니다. `양식` 폴더에서 빈 XLSX 양식과 데모 XLSX 파일을 확인할 수 있습니다.
같은 데이터 파일을 사용 중이면 두 번째 실행에서 안내 후 종료합니다. 데이터를 다시 열어도 이전 백업이 유지됩니다.

## 테스트

```powershell
dotnet run --project Tests/MilitarySupply.Tests.csproj
```

실행 결과에 `32 tests passed.`가 표시되면 모든 자동 테스트가 통과한 것입니다. 시험 범위는 [검증 결과](검증결과.md)에 정리했습니다.

## 배포용 빌드

저장소 폴더에서 아래 명령을 실행하면 실행 파일, XLSX 양식 2종, Paperlogy 라이선스가 `실행파일/win-x64`에 들어갑니다.

```powershell
dotnet publish MilitarySupply.csproj -c Release -r win-x64 --no-self-contained -o 실행파일/win-x64
```

배포 파일은 쓰기 가능한 폴더에 풉니다. .NET 11 Windows Desktop Runtime(x64)이 설치된 Windows에서 `MilitarySupply.exe`를 실행합니다.

## 글꼴

화면에 사용한 Paperlogy는 SIL Open Font License 1.1을 따릅니다. [라이선스 원문](Assets/Fonts/OFL.txt)
