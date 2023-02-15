using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    private GameObject player;

    private PlayerMovement playerMovement;
    private PlayerSkills playerSkills;
    private EntityGraphics playerGraphics;
    private EntityStats playerStats;

    private float extraDamage = 1f;

    private int lifes = 3;
    private int playerLevel = 1;
    private int experience;
    private int experiencePerLevel;
    public int dashModifierCounter;

    public static Action levelUpEvent;

    public static Action<int> lifesModifiedEvent;


    private void Awake() 
    {
        instance = this;
    }

    private void Start() 
    {
        // Get the player game object and its components
        player = GameObject.Find("player");

        playerMovement = player.GetComponent<PlayerMovement>();
        playerSkills = player.GetComponent<PlayerSkills>();
        playerGraphics = player.GetComponent<EntityGraphics>();
        playerStats = player.GetComponent<EntityStats>();
    }

    private void OnEnable() 
    {
        // Subscribe graphics to movement events
        PlayerMovement.dashEvent += delegate { playerGraphics.SetAnimatorTrigger("dash"); };
    }

    private void OnDisable() 
    {
        PlayerMovement.dashEvent -= delegate { playerGraphics.SetAnimatorTrigger("dash"); };
    }


    private void Update() 
    {
        // PLACEHOLDER
        if (Input.GetKeyDown(KeyCode.Q))
        {
            LevelUp();
        }
    }

    private void FixedUpdate() 
    {
        Vector2 movingDirection = InputManager.instance.GetMovingDirection();

        if(movingDirection != Vector2.zero)
        {
            playerGraphics.SetAnimatorFloat("horizontal", movingDirection.normalized.x);
            playerGraphics.SetAnimatorFloat("vertical", movingDirection.normalized.y);
        }
        
        playerGraphics.SetAnimatorBool("isMoving", movingDirection != Vector2.zero);
    }


    private void LevelUp()
    {
        playerLevel++;

        levelUpEvent?.Invoke();
    }
    
    public int GetPlayerLevel()
    {
        return this.playerLevel;
    }

    public float GetExperienceProgress()
    {
        return Mathf.InverseLerp(experiencePerLevel, 0, experience);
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
        this.lifes += modifier;

        if(this.lifes > 3)
        {
            this.lifes = 3;
        }

        lifesModifiedEvent?.Invoke(GetLifes());
    }
        
    public void ModifyDash(RuntimeAnimatorController animatorController, int duration)
    {
        playerMovement.SetDashAnimator(animatorController);
        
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


    public PlayerMovement GetPlayerMovement()
    {
        return this.playerMovement;
    }

    public PlayerSkills GetPlayerSkills()
    {
        return this.playerSkills;
    }


    public Transform GetPlayerTransform()
    {
        return player.transform;
    }

    public Vector3 GetPlayerPosition()
    {
        return this.player.transform.position;
    }
}