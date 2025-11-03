using UnityEngine;

public class JumpButtonRelay : MonoBehaviour
{
   private BallTapImpulse target;

   void Update()
   {
        // 参照が切れていたら都度探す（ボール再生成に強い）
        if(target == null) target = FindFirstObjectByType<BallTapImpulse>();
   }

   public void OnJump()
   {
        if(target == null) return;
        target.Jump();
        Debug.Log("Relay → BallTapImpulse.Jump() 呼び出し");
   }
}
