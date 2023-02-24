using System;
using System.Collections;

using UnityEngine;

public class PlayerMovement : EntityMovement
{
    [Header("Dash Settings")]

    [SerializeField] [Range(0, 500)]
    private int dashPower = 100;

    [SerializeField] [Range(0.1f, 5f)]
    private float dashDuration = 0.2f;
    
    [SerializeField] [Range(0.1f, 5f)]
    private float dashCooldown = 1f;

    [SerializeField]
    private GameObject dashGO;

    private bool canDash = true;
    private bool isDashing = false;

    private IAudioService audioService;
    private IParticlesService particlesService;

    private String dashSoundName = "regular_dash";

    public static Action dashEvent;

    [SerializeField]
    private GameObject dashTrailParticles;

    private ParticleSystem dashTrailParticlesSystem;


    private void Start() 
    {
        this.audioService = ServiceLocator.instance.GetService<IAudioService>();
        this.particlesService = ServiceLocator.instance.GetService<IParticlesService>();
    }


    public override void Move(float x, float y)
    {
        if(!isDashing)
        {
            base.Move(x, y);
        }
        
    }

    public override void Dash()
    {
        if(canDash)
        {
            StartCoroutine(DashCoroutine());

            dashGO.SetActive(true);

            audioService.PlaySound(dashSoundName);

            // [drobledo]: TODO -> Uncomment when particle system has been polished
            //
            // if(dashTrailParticlesSystem == null)
            // {
            //     dashTrailParticlesSystem = particlesService.CreateParticleSystem(dashTrailParticles);
            // }
            //
            // particlesService.PlayParticles(dashTrailParticlesSystem);

            dashEvent?.Invoke();
        }
    }

    private IEnumerator DashCoroutine()
    {
        canDash = false;
        isDashing = true;

        rigidBody.velocity += rigidBody.velocity * (dashPower / 100);

        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), true);

        yield return new WaitForSeconds(dashDuration);

        dashGO.SetActive(false);
        isDashing = false;

        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), false);

        yield return new WaitForSeconds(dashCooldown);

        canDash = true;
    }

    public void SetDashAnimator(RuntimeAnimatorController animatorController)
    {
        dashGO.GetComponent<Animator>().runtimeAnimatorController = animatorController;

        dashGO.GetComponent<SpriteRenderer>().enabled = true;

        dashGO.GetComponent<CircleCollider2D>().enabled = true;
    }

    public void SetDashSoundName(String dashSoundName)
    {
        this.dashSoundName = dashSoundName;
    }

    public void ResetDash()
    {
        dashGO.GetComponent<Animator>().runtimeAnimatorController = null;

        dashGO.GetComponent<SpriteRenderer>().enabled = false;

        dashGO.GetComponent<CircleCollider2D>().enabled = false;
    }
}
