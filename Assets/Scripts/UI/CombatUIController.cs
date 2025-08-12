using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class CombatUIController: MonoBehaviour
    {
        public Action AttackButtonClickEvent;
        public Action SuperAttackButtonClickEvent;
        
        [SerializeField] private Text killedEnemiesText;
        [SerializeField] private Text wavesText;
        [SerializeField] private SceneManager sceneManager;

        [SerializeField] private Button _baseAttackButton;
        [SerializeField] private Button _superAttackButton;
        [SerializeField] private CanvasGroup _cooldownBgCanvasGroup;

        private int _totalWavesCount;

        private void OnEnable()
        {
            sceneManager.EnemyKilledEvent += AddKilledEnemy;
            sceneManager.WaveStartedEvent += UpdateWaveCount;
            _baseAttackButton.onClick.AddListener(()=> AttackButtonClickEvent?.Invoke());
            _superAttackButton.onClick.AddListener(()=> SuperAttackButtonClickEvent?.Invoke());

            _totalWavesCount = sceneManager.GetTotalWavesCount;
        }

        private void OnDisable()
        {
            sceneManager.EnemyKilledEvent -= AddKilledEnemy;
            sceneManager.WaveStartedEvent -= UpdateWaveCount;
            
            _baseAttackButton.onClick.RemoveAllListeners();
            _superAttackButton.onClick.RemoveAllListeners();
        }

        private void UpdateWaveCount(int currentWave)
        {
            wavesText.text = $"Total: {_totalWavesCount}, Current: {currentWave}";
        }

        private readonly StringBuilder _stringBuilder = new();

        private void AddKilledEnemy(string enemyName)
        {
            _stringBuilder.AppendLine(enemyName);
            killedEnemiesText.text = _stringBuilder.ToString();
        }

        public void PlayCooldownAnimation(float duration)
        {
            StartCoroutine(DoCooldownFadeIn(duration));
        }
        
        private IEnumerator DoCooldownFadeIn(float duration)
        {
            _superAttackButton.interactable = false;
            _cooldownBgCanvasGroup.alpha = 0;
            var elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                var newAlpha = Mathf.Lerp(0, 1, elapsedTime / duration);
                _cooldownBgCanvasGroup.alpha = newAlpha;
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            _cooldownBgCanvasGroup.alpha = 1;
            _superAttackButton.interactable = true;
        }
    }
}