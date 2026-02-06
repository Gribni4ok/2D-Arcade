using UnityEngine;

public interface ICollectable : IComponent
{
    public Sprite GetCollectedStateSprite();
    public void OnDeliver();
    public void OnCollect();
    public void OnLose();
}
