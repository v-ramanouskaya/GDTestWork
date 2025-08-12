# TestWorkImplementation Notes
To avoid additional imports and keep changes to the existing project minimal:
- Legacy UI buttons used instead of TMPRO buttons
- Coroutines used instead of DOTween (button animation)
- Manual DI used instead of DI container (direct references)
- Animation events added via animation import settings (to avoid cloning existing animations)
