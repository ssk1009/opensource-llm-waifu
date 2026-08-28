# Open Source LLM Waifu

개인용 로컬 AI 캐릭터 프로젝트입니다.

## 현재 목표

1. Unity ↔ Ollama 통신
2. 대화 UI
3. `nomic-embed-text` 기반 임베딩
4. Unity 내 장기 기억 저장/검색(RAG)
5. 검색된 기억을 `gemma3` 대화 프롬프트에 결합
6. 이후 Blender/VRM 아바타 및 TTS 통합

## 확정 스택

- Unity (URP)
- C#
- Ollama
  - Chat: `gemma3`
  - Embedding: `nomic-embed-text`
- Blender
- UniVRM 1.0
- Git / GitHub / Git LFS

## Step 1 — Unity ↔ Ollama 연결 테스트

현재 `Assets/Scripts/LLM/OllamaClient.cs`와 `Assets/Scripts/LLM/OllamaConnectionTest.cs`를 사용해 Unity에서 로컬 Ollama에 요청을 보내는 최소 연결 테스트를 준비합니다.

### Unity에서 할 일

1. 이 저장소를 GitHub Desktop으로 로컬에 Clone합니다.
2. Unity Hub에서 저장소 폴더를 Unity 프로젝트로 생성/열 준비를 합니다.
3. Unity 프로젝트가 생성된 뒤 이 저장소의 `Assets/Scripts/LLM` 스크립트들이 프로젝트에 포함되어 있는지 확인합니다.
4. Ollama가 실행 중인지 확인합니다.
5. 터미널에서 `ollama list`를 실행하여 `gemma3`가 설치되어 있는지 확인합니다.
6. Unity Hierarchy에서 빈 GameObject를 만들고 이름을 `AIManager`로 지정합니다.
7. `AIManager`에 `OllamaClient`와 `OllamaConnectionTest`를 둘 다 붙입니다.
8. Play를 누릅니다.
9. Console에 `[Ollama Test] Response:` 뒤로 gemma3의 답변이 나오면 성공입니다.

> 첫 단계에서는 스트리밍을 사용하지 않습니다. Ollama `/api/chat` 요청에 `stream: false`를 보내 전체 응답을 한 번에 받아 구조를 단순하게 유지합니다.
