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
          Debug.Log("Relay.OnJump → BallTapImpulse.Jump()");

          if(target != null) 
          {
               target.Jump();
          }
          else
          {
              Debug.LogWarning("Relay: BallTapImpulse が見つからない"); 
          }
     }
}