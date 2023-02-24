public class AOEGraphics : EntityGraphics
{
    public override void AnimationEventDisable()
    {
        ObjectPoolController.instance.GetPool(ObjectPoolType.AOE).EnqueueObject(this.gameObject);
    }
}
