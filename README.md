# LLM_Mini_Game

# 🐤 LLM을 활용한 2D 미니게임 자동 생성 시스템 개발

## 1. 프로젝트 소개 (Project Overview)

본 프로젝트는 사용자의 자연어 입력을 LLM(Large Language Model)을 활용하여 JSON 형식의 게임 명세로 변환하고, 이를 Unity 게임 엔진에 적용하는 2D 미니게임 자동 생성 시스템입니다.

게임 개발 경험이 부족한 사용자도 복잡한 코드를 직접 수정하지 않고 자연어 입력을 통해 게임의 설정값을 변경할 수 있도록 개발하였습니다.

현재는 병아리 캐릭터가 점프하며 코인을 수집하는 2D 플랫폼 게임을 기반으로 프로토타입을 구현하였습니다.

## 2. 개발 환경 및 사용 기술 (Tech Stack)

| 기술 | 사용 목적 |
|---|---|
| Unity 6 | 2D 게임 제작 및 실행 |
| C# | 캐릭터 이동, 점프, 코인 수집 및 게임 관리 |
| Python | OpenAI API 호출 및 JSON 데이터 처리 |
| OpenAI API | 자연어 분석 및 게임 명세 생성 |
| GPT-4.1 mini | LLM 기반 자연어 처리 |
| JSON | 게임 설정 데이터 저장 및 전달 |
| JSON Schema | 게임 데이터 유효성 검증 |
| VS Code | 소스코드 작성 및 수정 |
| GitHub | 프로젝트 및 소스코드 관리 |

## 3. 시스템 동작 원리 (System Architecture)

전체 시스템은 다음과 같은 순서로 동작합니다.

1. 사용자가 Python 터미널에 원하는 게임 조건을 자연어로 입력합니다.
2. OpenAI API를 통해 사용자의 요청을 분석합니다.
3. LLM이 게임 설정값을 JSON 형식으로 생성합니다.
4. JSON Schema를 통해 데이터 형식과 허용 범위를 검증합니다.
5. 검증을 통과한 데이터를 Unity의 Assets/game.json 파일에 자동 저장합니다.
6. Unity의 GameManager가 JSON 데이터를 불러옵니다.
7. 코인 개수와 캐릭터의 점프 강도를 자동으로 적용합니다.
8. 사용자가 Unity에서 게임을 실행합니다.

이를 통해 기존 게임 코드를 매번 수정하지 않고도 자연어 입력을 기반으로 게임 설정을 변경할 수 있습니다.

## 4. 주요 구현 기능 (Features)

### 4.1 캐릭터 조작

- 병아리 캐릭터 구현
- 키보드를 이용한 좌우 이동
- 스페이스바를 이용한 점프
- Rigidbody 2D 및 Collider 2D를 이용한 물리 효과 구현

### 4.2 코인 수집 및 게임 클리어

- 코인 Prefab을 활용한 자동 생성
- 캐릭터와 코인의 접촉 감지
- 코인 수집 시 오브젝트 제거
- 현재 수집한 코인 개수 표시
- 모든 코인 수집 시 GAME CLEAR 메시지 출력

### 4.3 LLM 기반 게임 명세 생성

- 자연어 기반 사용자 요청 분석
- OpenAI API를 활용한 JSON 데이터 자동 생성
- 코인 개수 및 점프 강도 설정
- Unity 프로젝트에 게임 설정 자동 반영

### 4.4 데이터 유효성 검증

- JSON Schema 기반 데이터 검증
- 필수 항목 및 데이터 자료형 확인
- 게임 설정값의 허용 범위 검증
- 비정상 데이터 저장 방지
- Unity 내부의 추가적인 설정값 검증

## 5. 프로젝트 파일 구성 (Project Structure)

| 파일 및 폴더 | 설명 |
|---|---|
| Assets/ | Unity 게임 리소스 및 스크립트 |
| Assets/PlayerController.cs | 캐릭터 이동 및 점프 제어 |
| Assets/Coin.cs | 코인 충돌 감지 및 수집 |
| Assets/GameManager.cs | JSON 읽기, 코인 자동 생성 및 게임 진행 관리 |
| Assets/game.json | 게임 설정 데이터 |
| Assets/Scenes/ | Unity 게임 씬 |
| Packages/ | Unity 패키지 정보 |
| ProjectSettings/ | Unity 프로젝트 환경 설정 |
| generate_game.py | OpenAI API 호출 및 JSON 생성 프로그램 |
| requirements.txt | Python 실행에 필요한 라이브러리 목록 |
| README.md | 프로젝트 소개 및 실행 방법 |

Unity에서 자동으로 생성되는 Library, Temp 등의 폴더는 저장소에 포함하지 않았습니다.

## 6. 게임 명세 데이터 (JSON Specification)

사용자가 입력한 자연어는 다음과 같은 JSON 형식으로 변환됩니다.

### 사용자 입력 예시

“병아리가 점프 강도 10으로 코인 5개를 모으는 게임을 만들어 줘.”

### 생성되는 JSON 데이터 예시

```json
{
    "gameType": "platformer",
    "jumpPower": 10,
    "coinCount": 5,
    "winCondition": "collect_all_coins"
}
```

### 데이터 항목 설명

| 항목 | 설명 | 허용값 |
|---|---|---|
| gameType | 게임 유형 | platformer |
| jumpPower | 캐릭터 점프 강도 | 1~15 |
| coinCount | 자동 생성할 코인 개수 | 1~10 |
| winCondition | 게임 승리 조건 | collect_all_coins |

생성된 데이터는 JSON Schema 검증을 거친 후 Unity에 전달됩니다.

## 7. 설치 및 실행 방법 (Installation & Usage)

### STEP 1. 프로젝트 다운로드

GitHub 저장소의 Code 버튼을 클릭한 후 Download ZIP을 선택하여 프로젝트를 다운로드합니다.

다운로드한 ZIP 파일의 압축을 해제합니다.

### STEP 2. Unity 프로젝트 실행

1. Unity Hub를 설치합니다.
2. Unity 6 버전을 설치합니다.
3. Unity Hub에서 Add 또는 Add project from disk를 선택합니다.
4. 다운로드한 프로젝트 폴더를 선택합니다.
5. Unity 프로젝트를 실행합니다.
6. Assets/Scenes 폴더에서 제작된 게임 씬을 엽니다.

Library 폴더는 Unity 프로젝트를 처음 실행할 때 자동으로 생성됩니다.

### STEP 3. Python 실행 환경 구성

Python 3을 설치한 후 터미널에서 다운로드한 프로젝트 폴더로 이동합니다.

다음 명령어를 순서대로 실행합니다.

```bash
python3 -m venv .venv
```

macOS 가상환경 활성화:

```bash
source .venv/bin/activate
```

필요한 라이브러리를 설치합니다.

```bash
python -m pip install openai jsonschema
```

requirements.txt 파일을 사용하는 경우 다음 명령어로 설치할 수도 있습니다.

```bash
python -m pip install -r requirements.txt
```

### STEP 4. OpenAI API 키 설정

OpenAI API 홈페이지에서 개인 API 키를 발급받습니다.

https://platform.openai.com/api-keys

macOS 기본 터미널(zsh)에서 다음 명령어를 실행합니다.

```bash
read -s OPENAI_API_KEY
```

발급받은 API 키를 입력한 후 Enter를 누릅니다.

```bash
export OPENAI_API_KEY
```

보안상의 이유로 실제 API 키는 GitHub 저장소에 포함하지 않았습니다. 사용자는 자신의 API 키를 발급받아야 하며, API 사용 시 별도의 이용 요금이 발생할 수 있습니다.

### STEP 5. 게임 생성 프로그램 실행

Unity의 Play 모드를 종료한 상태에서 Python 프로그램을 실행합니다.

```bash
python generate_game.py
```

다음과 같은 입력 메시지가 나타납니다.

```text
만들고 싶은 게임을 입력하세요:
```

원하는 게임 조건을 자연어로 입력합니다.

```text
병아리가 점프 강도 10으로 코인 5개를 모으는 게임을 만들어 줘.
```

### STEP 6. JSON 생성 및 검증

OpenAI API가 자연어를 분석하여 JSON 형식의 게임 명세를 생성합니다.

정상적으로 검증되면 다음과 같은 결과가 출력됩니다.

```text
JSON Schema 검증 성공!

{
    "gameType": "platformer",
    "jumpPower": 10,
    "coinCount": 5,
    "winCondition": "collect_all_coins"
}
```

이후 Unity 프로젝트의 Assets 폴더 경로를 입력합니다.

```text
Unity Assets 폴더 경로:
```

Unity의 Project 창에서 Assets 폴더를 우클릭하고 Show in Finder를 선택하면 해당 경로를 확인할 수 있습니다.

경로 입력이 완료되면 game.json 파일이 자동으로 업데이트됩니다.

### STEP 7. Unity 게임 실행

Unity로 돌아가 Play 버튼을 클릭합니다.

생성된 JSON 데이터에 따라 코인 개수와 점프 강도가 자동으로 적용됩니다.

게임 화면에서 다음과 같은 정보를 확인할 수 있습니다.

```text
Coins: 0 / 5
Jump Power: 10
```

## 8. 게임 조작 방법 (Controls)

| 키보드 | 동작 |
|---|---|
| ← | 왼쪽 이동 |
| → | 오른쪽 이동 |
| Space | 점프 |

생성된 코인을 모두 수집하면 화면에 GAME CLEAR! 메시지가 출력됩니다.

## 9. 검증 실험 (Validation Test)

게임 명세의 유효성과 비정상 데이터 감지 여부를 확인하기 위해 다음과 같은 실험 조건을 구성하였습니다.

| Test | 코인 개수 | 점프 강도 | 예상 검증 결과 |
|---|---:|---:|---|
| Test 1 | 3 | 8 | PASS |
| Test 2 | 5 | 8 | PASS |
| Test 3 | 7 | 10 | PASS |
| Test 4 | 0 | 8 | FAIL |
| Test 5 | 3 | 99 | FAIL |

정상적인 설정값은 검증을 통과하도록 구성하였으며, 허용 범위를 벗어난 설정값은 오류로 처리하도록 구현하였습니다.

또한 OpenAI API와 Unity의 연동을 통해 자연어 입력에 따른 코인 개수 및 점프 강도 변경 기능이 정상적으로 작동하는 것을 확인하였습니다.

## 10. 최종 구현 결과 (Results)

본 프로젝트를 통해 다음과 같은 기능을 구현하였습니다.

- Unity 기반 2D 미니게임 제작
- 캐릭터 이동 및 점프 기능 구현
- 코인 자동 생성 및 수집 기능 구현
- 자연어 기반 JSON 게임 명세 자동 생성
- JSON Schema 유효성 검증
- OpenAI API와 Unity 연동
- 게임 설정값 자동 반영

이를 통해 LLM을 활용하여 기존 게임 코드를 직접 수정하지 않고도 사용자 요구사항에 따라 게임 설정을 변경할 수 있음을 확인하였습니다.

## 11. 한계점 및 향후 발전 방향 (Limitations & Future Work)

현재 시스템은 미리 제작된 2D 플랫폼 게임을 기반으로 코인 개수와 점프 강도 등의 제한된 설정값을 변경하는 프로토타입입니다.

향후 다음과 같은 기능을 추가하여 시스템을 확장할 수 있습니다.

- 다양한 게임 장르 지원
- 게임 맵 및 발판 자동 생성
- 자연어 입력 전용 사용자 인터페이스 개발
- 캐릭터 및 게임 오브젝트 자동 생성
- 게임 난이도 자동 설정
- 다양한 게임 승리 조건 지원

## 12. 기대효과 (Expected Benefits)

- 게임 개발 초보자의 접근성 향상
- 초기 게임 프로토타입 제작 시간 단축
- 반복적인 게임 설정 작업 감소
- 자연어 기반 게임 제작 환경 제공
- 생성형 인공지능의 게임 개발 분야 활용 가능성 확인

## 13. 개발자 (Developer)

- 개발자: 김지은
- 프로젝트 유형: 캡스톤디자인
- 프로젝트명: LLM을 활용한 2D 미니게임 자동 생성 시스템 개발
