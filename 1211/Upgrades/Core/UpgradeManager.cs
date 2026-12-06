using System;
using System.Collections;
using System.Collections.Generic;
using Gamekit3D;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Upgrades
{
    // 난이도 단계 (업그레이드 #28에서 사용)
    public enum Difficulty { Easy = 0, Normal = 1, Hard = 2 }

    // 스테이지 결과 데이터 (업그레이드 #10 결과 화면, #11 기록 저장에서 사용)
    public struct StageResult
    {
        public string stageName;
        public float time;
        public int kills;
        public int coins;
        public int score;
    }

    /// <summary>
    /// 모든 업그레이드의 중심(허브) 스크립트.
    /// - 게임이 시작되면 자동으로 생성됩니다(씬에 직접 배치할 필요 없음).
    /// - 씬이 바뀌어도 사라지지 않고(DontDestroyOnLoad) 점수·처치 수 같은 기록을 유지합니다.
    /// - 각 업그레이드 기능(컴포넌트)을 이 오브젝트에 붙이고, 기능끼리 이벤트로 소통하게 합니다.
    /// </summary>
    public class UpgradeManager : MonoBehaviour
    {
        public static UpgradeManager Instance { get; private set; }

        // ───────── 현재 플레이어 정보 ─────────
        public PlayerController Player { get; private set; }
        public Damageable PlayerHealth { get; private set; }
        public CharacterController PlayerCC { get; private set; }
        public Animator PlayerAnimator { get; private set; }

        /// <summary>플레이어가 있는 게임 씬(Level1, Level2 등)인지 여부</summary>
        public bool InGameplay { get { return Player != null; } }

        /// <summary>일시정지 중이거나 컷신 등으로 조작이 막혀 있으면 true → HUD를 숨기고 입력을 무시</summary>
        public bool IsBlocked
        {
            get
            {
                if (Time.timeScale <= 0f) return true;
                if (PlayerInput.Instance != null && !PlayerInput.Instance.HaveControl()) return true;
                return false;
            }
        }

        /// <summary>플레이어가 살아 있고 조작 가능한 상태인지</summary>
        public bool PlayerCanAct
        {
            get { return InGameplay && !IsBlocked && !Player.respawning && PlayerHealth != null && PlayerHealth.currentHitPoints > 0; }
        }

        // ───────── 세션(한 번의 플레이) 기록 ─────────
        public string CurrentStage { get; private set; }
        public int Score { get; private set; }
        public int TotalKills { get; private set; }
        public int Deaths { get; set; }
        public int StageKills { get; private set; }
        public int StageCoins { get; private set; }
        public int TotalCoins { get; private set; }
        public float StageTime { get; private set; }
        public float LastPlayerDamageTime { get; private set; }

        public Difficulty CurrentDifficulty { get; private set; }

        // ───────── 이벤트 (기능들이 구독해서 반응) ─────────
        public event Action<PlayerController> StageStarted;          // 게임 씬 시작
        public event Action<StageResult> StageCleared;               // 다음 스테이지로 넘어감
        public event Action<Damageable, int> EnemyHit;               // 적이 맞음 (대상, 데미지)
        public event Action<Damageable> EnemyKilled;                 // 적 처치
        public event Action<Damageable> ObjectDestroyed;             // 상자 등 적이 아닌 물체 파괴
        public event Action PlayerDamaged;                           // 플레이어 피격
        public event Action PlayerDied;                              // 플레이어 사망
        public event Action<Vector3> CoinCollected;                  // 코인 획득
        public event Action<int, string> ScoreAdded;                 // 점수 추가 (점수, 이유)
        public event Action<Difficulty> DifficultyChanged;           // 난이도 변경

        // 공용 도구
        public ProceduralSfx Sfx { get; private set; }
        public ToastDisplay Toasts { get; private set; }
        public EnemyTracker Tracker { get; private set; }

        // ───────── 자동 생성 ─────────
        // [RuntimeInitializeOnLoadMethod] : 게임 실행 시 유니티가 자동으로 호출해 주는 함수.
        // 덕분에 어떤 씬에서 플레이를 눌러도 업그레이드가 적용됩니다.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoCreate()
        {
            if (Instance != null) return;
            GameObject go = new GameObject("[UpgradeManager]");
            DontDestroyOnLoad(go);
            go.AddComponent<UpgradeManager>();
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            CurrentDifficulty = (Difficulty)PlayerPrefs.GetInt("Upg_Difficulty", (int)Difficulty.Normal);

            // 공용 도구 먼저 생성
            Sfx = gameObject.AddComponent<ProceduralSfx>();
            Toasts = gameObject.AddComponent<ToastDisplay>();          // #1 알림 메시지
            Tracker = gameObject.AddComponent<EnemyTracker>();

            // ───── 업그레이드 기능 30개 + 보너스 ─────
            gameObject.AddComponent<PlayTimerHUD>();         // #2  플레이 타이머
            gameObject.AddComponent<KillCounterHUD>();       // #3  처치 수
            gameObject.AddComponent<ScoreSystem>();          // #4  점수
            gameObject.AddComponent<ComboCounter>();         // #5  콤보
            gameObject.AddComponent<DamagePopups>();         // #6  데미지 숫자
            gameObject.AddComponent<EnemyHealthBars>();      // #7  적 체력바
            gameObject.AddComponent<Minimap>();              // #8  미니맵
            gameObject.AddComponent<HelpOverlay>();          // #9  도움말
            gameObject.AddComponent<StageClearScreen>();     // #10 스테이지 클리어 화면
            gameObject.AddComponent<BestRecords>();          // #11 최고 기록 저장
            gameObject.AddComponent<TitleRecordBoard>();     // #12 타이틀 기록판
            gameObject.AddComponent<SprintAbility>();        // #13 달리기
            gameObject.AddComponent<StaminaSystem>();        // #14 스태미나
            gameObject.AddComponent<DoubleJump>();           // #15 더블 점프
            gameObject.AddComponent<DashAbility>();          // #16 대시
            gameObject.AddComponent<HealthRegen>();          // #17 자동 체력 회복
            gameObject.AddComponent<HealthDrops>();          // #18 회복 아이템 드롭
            gameObject.AddComponent<CoinSpawner>();          // #19 코인 수집
            gameObject.AddComponent<CoinMagnet>();           // #20 코인 자석
            gameObject.AddComponent<KillStreak>();           // #21 연속 처치 알림
            gameObject.AddComponent<HitStop>();              // #22 히트스톱
            gameObject.AddComponent<KillCameraShake>();      // #23 처치 카메라 흔들림
            gameObject.AddComponent<DamageFlash>();          // #24 피격 화면 플래시
            gameObject.AddComponent<LowHealthWarning>();     // #25 저체력 경고
            gameObject.AddComponent<DeathScreen>();          // #26 사망 화면
            //                                                  #27 효과음 = ProceduralSfx (위에서 생성)
            gameObject.AddComponent<DifficultySelect>();     // #28 난이도
            gameObject.AddComponent<MouseSensitivity>();     // #29 마우스 감도
            gameObject.AddComponent<ScreenshotCapture>();    // #30 스크린샷
            gameObject.AddComponent<GodModeCheat>();         // 보너스: 시연용 무적 치트

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void Start()
        {
            // 처음 실행된 씬은 sceneLoaded 이벤트가 이미 지나갔으므로 직접 한 번 처리
            StartCoroutine(SetupScene());
        }

        void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
                SaveAll();
                Instance = null;
            }
        }

        void OnApplicationQuit()
        {
            SaveAll();
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            StartCoroutine(SetupScene());
        }

        // 씬이 바뀔 때마다 호출: 게임 씬인지 판별하고 스테이지 시작/클리어를 처리
        IEnumerator SetupScene()
        {
            yield return null; // 씬의 오브젝트들이 Awake/Start를 마칠 때까지 한 프레임 대기

            PlayerController pc = FindFirstObjectByType<PlayerController>();
            string sceneName = SceneManager.GetActiveScene().name;

            if (pc != null)
            {
                if (pc == Player) yield break; // 같은 플레이어 그대로 (추가 로드 등)

                bool wasInGameplay = !string.IsNullOrEmpty(CurrentStage);

                if (wasInGameplay && CurrentStage != sceneName && StageTime > 3f)
                {
                    // 다른 게임 씬으로 넘어감 = 이전 스테이지 클리어
                    StageResult result = new StageResult
                    {
                        stageName = CurrentStage,
                        time = StageTime,
                        kills = StageKills,
                        coins = StageCoins,
                        score = Score
                    };
                    int bonus = 1000 + Mathf.Max(0, 600 - Mathf.RoundToInt(StageTime)) * 5;
                    AddScore(bonus, "STAGE CLEAR");
                    result.score = Score;
                    if (StageCleared != null) StageCleared(result);
                }
                else if (!wasInGameplay)
                {
                    StartNewSession();
                }

                BeginStage(pc, sceneName);
            }
            else
            {
                // 타이틀 화면 등 플레이어가 없는 씬
                if (!string.IsNullOrEmpty(CurrentStage))
                    SaveAll();
                CurrentStage = null;
                Player = null;
                PlayerHealth = null;
            }
        }

        void StartNewSession()
        {
            Score = 0;
            TotalKills = 0;
            TotalCoins = 0;
            Deaths = 0;
            PlayerPrefs.SetInt("Upg_PlayCount", PlayerPrefs.GetInt("Upg_PlayCount", 0) + 1);
        }

        void BeginStage(PlayerController pc, string sceneName)
        {
            Player = pc;
            PlayerHealth = pc.GetComponent<Damageable>();
            PlayerCC = pc.GetComponent<CharacterController>();
            PlayerAnimator = pc.GetComponent<Animator>();
            CurrentStage = sceneName;
            StageTime = 0f;
            StageKills = 0;
            StageCoins = 0;
            LastPlayerDamageTime = -999f;

            // 플레이어의 피격/사망 이벤트에 연결 (원본 Damageable의 UnityEvent 사용)
            if (PlayerHealth != null)
            {
                PlayerHealth.OnReceiveDamage.AddListener(HandlePlayerDamaged);
                PlayerHealth.OnDeath.AddListener(HandlePlayerDied);
            }

            if (StageStarted != null) StageStarted(pc);
        }

        void Update()
        {
            if (InGameplay && !IsBlocked && !Player.respawning)
                StageTime += Time.deltaTime;
        }

        // ───────── 다른 기능들이 호출하는 함수들 ─────────

        public void AddScore(int basePoints, string reason)
        {
            float mult = CurrentDifficulty == Difficulty.Easy ? 0.8f : CurrentDifficulty == Difficulty.Hard ? 1.5f : 1f;
            int pts = Mathf.RoundToInt(basePoints * mult);
            Score = Mathf.Max(0, Score + pts);
            if (ScoreAdded != null) ScoreAdded(pts, reason);
        }

        public void SetDifficulty(Difficulty d)
        {
            CurrentDifficulty = d;
            PlayerPrefs.SetInt("Upg_Difficulty", (int)d);
            if (DifficultyChanged != null) DifficultyChanged(d);
        }

        public void Toast(string message, Color color)
        {
            if (Toasts != null) Toasts.Show(message, color);
        }

        public void Toast(string message)
        {
            Toast(message, Color.white);
        }

        /// <summary>플레이어 체력을 회복하고 하트 UI를 갱신</summary>
        public bool HealPlayer(int amount)
        {
            if (PlayerHealth == null) return false;
            if (!PlayerHealth.UpgradeHeal(amount)) return false;

            // 원본 HealthUI(하트)를 찾아서 갱신
            HealthUI[] uis = FindObjectsByType<HealthUI>(FindObjectsSortMode.None);
            for (int i = 0; i < uis.Length; i++)
            {
                if (uis[i].representedDamageable == PlayerHealth)
                    uis[i].ChangeHitPointUI(PlayerHealth);
            }
            return true;
        }

        public void RegisterCoin(Vector3 position)
        {
            StageCoins++;
            TotalCoins++;
            PlayerPrefs.SetInt("Upg_LifetimeCoins", PlayerPrefs.GetInt("Upg_LifetimeCoins", 0) + 1);
            AddScore(50, "COIN");
            Sfx.Play(SfxType.Coin);
            if (CoinCollected != null) CoinCollected(position);
        }

        // EnemyTracker가 호출
        public void ReportEnemyHit(Damageable d, int damage)
        {
            if (EnemyHit != null) EnemyHit(d, damage);
        }

        public void ReportEnemyKilled(Damageable d)
        {
            TotalKills++;
            StageKills++;
            PlayerPrefs.SetInt("Upg_LifetimeKills", PlayerPrefs.GetInt("Upg_LifetimeKills", 0) + 1);
            if (EnemyKilled != null) EnemyKilled(d);
        }

        public void ReportObjectDestroyed(Damageable d)
        {
            if (ObjectDestroyed != null) ObjectDestroyed(d);
        }

        void HandlePlayerDamaged()
        {
            LastPlayerDamageTime = Time.time;
            if (PlayerDamaged != null) PlayerDamaged();
        }

        void HandlePlayerDied()
        {
            LastPlayerDamageTime = Time.time;
            Deaths++;
            PlayerPrefs.SetInt("Upg_LifetimeDeaths", PlayerPrefs.GetInt("Upg_LifetimeDeaths", 0) + 1);
            if (PlayerDied != null) PlayerDied();
        }

        public void SaveAll()
        {
            if (Score > PlayerPrefs.GetInt("Upg_BestScore", 0))
                PlayerPrefs.SetInt("Upg_BestScore", Score);
            PlayerPrefs.Save();
        }

        /// <summary>데미지 숫자, 체력바 등을 그릴 때 쓰는 메인 카메라</summary>
        public static Camera ViewCamera
        {
            get
            {
                Camera c = Camera.main;
                if (c != null) return c;
                Camera[] all = Camera.allCameras;
                for (int i = 0; i < all.Length; i++)
                    if (all[i].targetTexture == null) return all[i];
                return null;
            }
        }
    }
}
