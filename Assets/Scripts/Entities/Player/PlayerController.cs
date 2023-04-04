using System;
using System.Collections;

using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    [SerializeField]
    private GameObject player;

    private PlayerMovement playerMovement;
    private PlayerSkills playerSkills;
    private PlayerGraphics playerGraphics;
    private EntityStats playerStats;
    private EntityCollisions playerCollisions;

    private IInputService inputService;
    private IDeviceService deviceService;
    private IAudioService audioService;
    private IGameFlowService gameFlowService;

    private MoveCommand moveButton;

    private float extraDamage = 1f;

    private int lifes = 3;
    private int playerLevel = 1;
    private int experience;
    private int experiencePerLevel = 10;
    private int dashModifierCounter;

    [SerializeField] [Range(0.1f, 5f)]
    private float recoveryTime = 2f;

    private bool isOnRecovery = false;

    public static Action levelUpEvent;
    public static Action playerDeathEvent;

    public static Action<int> lifesModifiedEvent;

    public static Action<float> experienceModifiedEvent;


    private void Awake() 
    {
        instance = this;

        ServiceLocator.instance.SetService<IInputService>(new InputHandler());
        ServiceLocator.instance.SetService<IDeviceService>(new DeviceHandler());

        inputService = ServiceLocator.instance.GetService<IInputService>();
        deviceService = ServiceLocator.instance.GetService<IDeviceService>();
        gameFlowService = ServiceLocator.instance.GetService<IGameFlowService>();

        playerMovement =   GetPlayerComponent<PlayerMovement>();
        playerSkills =     GetPlayerComponent<PlayerSkills>();
        playerGraphics =   GetPlayerComponent<PlayerGraphics>();
        playerStats =      GetPlayerComponent<EntityStats>();
        playerCollisions = GetPlayerComponent<EntityCollisions>();
    }

    private void Start() 
    {
        audioService = ServiceLocator.instance.GetService<IAudioService>();

        moveButton = inputService.GetMoveButton();
    }

    private void OnEnable() 
    {
        PlayerMovement.dashEvent += delegate { playerGraphics.SetAnimatorTrigger("dash"); };

        playerCollisions.SubscribeDelegate( delegate { ModifyLifes(-1); } );

        EnemyCollisions.enemyDeathEvent += GainExperience;
    }

    private void OnDisable() 
    {
        PlayerMovement.dashEvent -= delegate { playerGraphics.SetAnimatorTrigger("dash"); };

        playerCollisions.UnSubscribeDelegate( delegate { ModifyLifes(-1); } );

        EnemyCollisions.enemyDeathEvent -= GainExperience;
    }

    public void OnDeviceChange(PlayerInput playerInput)
    {
        if(deviceService != null && inputService != null)
        {
            deviceService.OnDeviceChange(playerInput);
        }
    }


    private void Update() 
    {
        // [drobledo]: PLACEHOLDER
        if (Input.GetKeyDown(KeyCode.Q))
        {
            LevelUp();
        }
    }

    private void FixedUpdate() 
    {
        Vector2 movingDirection = inputService.GetMovingDirection();

        moveButton.ExecuteWithParameters(new object[] {movingDirection.x, movingDirection.y});
    }


    private void LevelUp()
    {
        playerLevel++;

        audioService.PlaySound("level_up");

        levelUpEvent?.Invoke();
    }
    
    public int GetPlayerLevel()
    {
        return this.playerLevel;
    }

    public void GainExperience(int experience)
    {
        Debug.Log(experience);

        this.experience += experience;

        if(this.experience >= experiencePerLevel)
        {
            this.experience = 0;

            this.experiencePerLevel += 2;

            LevelUp();
        }

        experienceModifiedEvent?.Invoke(GetExperienceProgress());
    }

    public float GetExperienceProgress()
    {
        return Mathf.InverseLerp(0, experiencePerLevel, experience);
    }


    public void ModifySpeed(float modifier, int duration)
    {
        playerStats.ModifyStat(
            Stat.SPEED,
            modifier,
            duration,
            new EntityStats.SetStatDelegate(playerMovement.SetSpeed),
            new EntityStats.GetStatDelegate(playerMovement.GetSpeed)
        );
    }

    public void ModifyExtraDamage(float modifier, int duration)
    {
        playerStats.ModifyStat(
            Stat.DAMAGE,
            modifier,
            duration,
            new EntityStats.SetStatDelegate(SetExtraDamage),
            new EntityStats.GetStatDelegate(GetExtraDamage)
        );
    }

    public void ModifyCoolDownReduction(float modifier, int duration)
    {
        playerStats.ModifyStat(
            Stat.DAMAGE,
            modifier,
            duration,
            new EntityStats.SetStatDelegate(playerSkills.SetCoolDownReduction),
            new EntityStats.GetStatDelegate(playerSkills.GetCoolDownReduction)
        );
    }

    public void ModifyLifes(int modifier)
    {
        if(modifier < 0 && isOnRecovery)
        {
            return;
        }

        this.lifes += modifier;

        if(this.lifes > 3)
        {
            this.lifes = 3;
        }

        if(modifier < 0)
        {
            audioService.PlaySound("player_hit");

            if(lifes <= 0)
            {
                playerDeathEvent?.Invoke();
            }

            else
            {
                StartCoroutine(Recovery());

                playerGraphics.PlayRecoveryAnimation(recoveryTime);

                lifesModifiedEvent?.Invoke(GetLifes());
            }
        }
    }
        
    public void ModifyDash(RuntimeAnimatorController animatorController, int duration, String dashSoundName)
    {
        playerMovement.SetDashAnimator(animatorController);

        playerMovement.SetDashSoundName(dashSoundName);
        
        dashModifierCounter = duration + 1;

        // Create delegate for reset
        if(duration > 0)
        {
            CardController.cardDiscartedEvent += delegate 
            {
                dashModifierCounter--;

                if(dashModifierCounter <= 0)
                {
                    playerMovement.ResetDash();
                }
            };
        }
    }


    private IEnumerator Recovery()
    {
        isOnRecovery = true;

        yield return new WaitForSeconds(recoveryTime);

        isOnRecovery = false;
    }


    public void SetExtraDamage(float extraDamage)
    {
        this.extraDamage = extraDamage;
    }

    public float GetExtraDamage()
    {
        return this.extraDamage;
    }

    public int GetLifes()
    {
        return this.lifes;
    }

    public T GetPlayerComponent<T>()
    {
        return player.GetComponent<T>();
    }

    public Transform GetPlayerTransform()
    {
        return player.transform;
    }

    public void SetPlayerPosition(Vector3 target)
    {
        player.transform.position = target;
    }

    public Vector3 GetPlayerPosition()
    {
        return this.player.transform.position;
    }
}