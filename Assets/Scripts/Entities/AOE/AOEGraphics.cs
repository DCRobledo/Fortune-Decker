public class AOEGraphics : EntityGraphics
{
    public override void AnimationEventDisable()
    {
        this.transform.SetParent(null);

        ObjectPoolController.instance.GetPool(ObjectPoolType.AOE).EnqueueObject(this.gameObject);
    }
}
