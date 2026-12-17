# 프로젝트 진행 현황

## 목적

현재 Unity 콘텐츠의 진행 중인 작업과 구현 스크립트를 정리하여 프로젝트 진행 상황을 파악한다. 완료한 작업의 이력은 `work-logs/` 디렉터리가 담당한다.

## 현재 진행 중인 작업

<!--
작업마다 아래 형식을 반복한다.
상태: 진행 중 / 사용자 결정 대기 / 사용자 작업 대기 / 사용자 확인 대기 / 중단
진행 중인 작업이 없으면 '- 없음.'으로 작성한다.

- 작업: 플레이어 키보드 조작 구현
- 상태: 사용자 확인 대기
- 작업 문서: [작업 기록](work-logs/YYYY-MM-DD-NN-작업명.md)
-->

- 없음.

## 작업 이력

<!--
작업 이력은 이 문서에 나열하지 않는다. 같은  목록이 두 곳에 있으면 어긋나기 때문이다.
-->
- 완료된 작업의 이력은 `work-logs/`에서 `TEMPLATE.md`와 위 「현재 진행 중인 작업」에 연결된 문서를 제외한 작업 문서로 확인한다.
- 각 작업의 완료 여부와 완료일은 문서 상단의 `상태`에서 확인하고, 진행 및 사용자 확인 결과는 `진행 현황`과 `사용자 작업`에서 확인한다.


## 구현 스크립트

<!--
직접 구현한 C# 파일을 아래 형식으로 기록한다.
파일 경로는 프로젝트 루트 기준의 링크로 작성하고, 역할은 핵심 책임을 한 문장으로 요약한다.
아래 파일은 형식 예시이며, 실제 목록에는 존재하는 파일만 등록한다.

| 파일 | 역할 |
|---|---|

| [Assets/Editor/WhiteCubeGalleryBuilder.cs](Assets/Editor/WhiteCubeGalleryBuilder.cs) | 화이트 큐브 전시공간의 씬, 머티리얼, 조명과 프리뷰를 생성한다. |
| [Assets/Scripts/CarController.cs](Assets/Scripts/CarController.cs) | 플레이어의 가속·제동·조향을 처리한다. |
-->

| 파일 | 역할 |
|---|---|
| [Assets/Scripts/PlayerMovement.cs](Assets/Scripts/PlayerMovement.cs) | WASD 이동, 화면 경계 제한, 좌우 이동 시 외형 기울기를 처리한다. |
| [Assets/Scripts/PlayerShooting.cs](Assets/Scripts/PlayerShooting.cs) | 왼쪽 버튼을 누르는 동안 연사하고 오른쪽 클릭으로 부채꼴 세 발을 발사한다. |
| [Assets/Scripts/Bullet.cs](Assets/Scripts/Bullet.cs) | 총알을 발사 방향으로 이동시키고 명중하거나 수명이 끝나면 제거한다. |
| [Assets/Scripts/Enemy.cs](Assets/Scripts/Enemy.cs) | 생성 시 정한 방향으로 이동하고 총알 및 Player 접촉을 처리한다. |
| [Assets/Scripts/EnemySpawner.cs](Assets/Scripts/EnemySpawner.cs) | 일정 간격으로 화면 위쪽에 Enemy 한 개를 생성한다. |
| [Assets/Scripts/DestroyOutsideGameView.cs](Assets/Scripts/DestroyOutsideGameView.cs) | 게임 카메라 화면을 완전히 벗어난 총알과 적을 제거한다. |
| [Assets/Scripts/GameScore.cs](Assets/Scripts/GameScore.cs) | 현재 점수와 최고 점수를 표시하고 갱신된 최고 기록을 저장한다. |
| [Assets/Scripts/EnemyShooting.cs](Assets/Scripts/EnemyShooting.cs) | 생성된 적이 일정 시간마다 Player를 향해 한 발씩 발사한다. |
| [Assets/Scripts/EnemyBullet.cs](Assets/Scripts/EnemyBullet.cs) | 적 탄을 발사 방향으로 이동시키고 Player 접촉을 처리한다. |
| [Assets/Scripts/PlayerHealth.cs](Assets/Scripts/PlayerHealth.cs) | 목숨과 무적 시간을 관리하고 남은 목숨을 표시한다. |
| [Assets/Scripts/GameOver.cs](Assets/Scripts/GameOver.cs) | 게임오버 화면을 표시하고 R 키로 현재 씬을 다시 시작한다. |

