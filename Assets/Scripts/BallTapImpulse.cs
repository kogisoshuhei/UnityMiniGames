using UnityEngine;

[RequireComponent(typeof(Rigidbody))]

public class BallTapImpulse : MonoBehaviour
{
    [Header("tap Timing")]
    public float impulse = 8f; // 通常の跳ねる力
    public float perfectBonus = 1.2f; // パーフェクト時の倍率
    public float perfectWindow = 0.5f; // 床に触れてから有効な時間
    public float perfectThreshold = 0.1f; // パーフェクト判定幅（秒）
    public Color readyColor = Color.red; // 色が赤（変化用）
    public Color perfectColor = Color.yellow; // 色が黄（成功時）
    public Color normalColor = Color.white; // 色が白
    public UnityEngine.UI.Image jumpButtonImage;
    public Color activeColor = Color.white;
    public Color inactiveColor = new Color(1, 1, 1, 0.35f);

    private Rigidbody rb;
    private Renderer rend;
    private float lastBounceTime = -1f;
    private bool canTap = false;
    private float bestHeight = 0f;
    private bool inPerfectZone = false;

    public Game01Manager manager; // スコア送信用

    void Awake() 
    {
        rb = GetComponent<Rigidbody>();
        rend = GetComponent<Renderer>();
        if(manager == null)
        {
            manager = FindFirstObjectByType<Game01Manager>();
        }
    } 

    void Update()
    {
        if(jumpButtonImage != null)
        {
            jumpButtonImage.color = canTap ? activeColor : inactiveColor;
        }

        // 跳ねるチャンス中は赤く光る
        if(!canTap) return;

        float elapsed = Time.time - lastBounceTime;
        inPerfectZone = elapsed < perfectThreshold;

        // 色変化
        if(elapsed < perfectThreshold) 
        {
            rend.material.color = perfectColor;
        }
        else if(elapsed < perfectWindow) 
        {
            rend.material.color = readyColor;
        }
        else
        {
            canTap =false;
            rend.material.color = normalColor;
        }

        // 高度更新
        if(transform.position.y > bestHeight)
        {
            bestHeight = transform.position.y;
            manager.UpdateHeight(bestHeight);
        }

    }

    void LateUpdate()
    {
        if(jumpButtonImage) 
        {
           jumpButtonImage.color = canTap ? activeColor : inactiveColor; 
        }
    }

    public void Jump()
    {

        Debug.Log($"JUMP()入り canTap={canTap}, dt={Time.time - lastBounceTime:0.000}");

        if(!canTap || Time.time - lastBounceTime > perfectWindow) 
        {
            Debug.Log("→ 受付外で return");
            return;
        }
  
        float elapsed = Time.time - lastBounceTime;
        float power = impulse;

        if(elapsed < perfectThreshold)
        {
            power *= perfectBonus;

            rb.linearVelocity = Vector3.zero;
            rb.AddForce(Vector3.up * power, ForceMode.VelocityChange);

            canTap = false;
            rend.material.color = normalColor;

            Debug.Log($"JUMP発動！ power={power}, elapsed={elapsed:0.000}");
        }
    }

    void OnCollisionEnter(Collision other)
    {
        var go = other.collider.gameObject;
        Debug.Log($"衝突: {go.name} tag={go.tag}");

        if(go.CompareTag("Floor") || go.transform.root.CompareTag("Floor"))
        {
            lastBounceTime = Time.time;
            canTap = true;
            Debug.Log("床に接触 → canTap = true, 受付開始");
        }
    }
}