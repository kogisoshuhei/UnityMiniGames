using UnityEngine;

[RequireComponent(typeof(Rigidbody))]

public class BallTapImpulse : MonoBehaviour
{
    //[Header("Game")]
    //[SerializeField] private global::Game01Manager manager;

    [Header("tap Timing")]
    public float impulse = 5f; // 通常の跳ねる力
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

    private Game01Manager manager;

    public void OnGameStart()
    {
        // カウントダウン後のスタート時リセット
        canTap = false;
        inPerfectZone = false;
        lastBounceTime = Time.time;         // 直後の誤作動防止
        if (rend) rend.material.color = normalColor;  // ★ グレー対策：開始時に通常色へ
    }

    void Awake() 
    {
        rb = GetComponent<Rigidbody>();
        rend = GetComponent<Renderer>();

        if(manager == null) manager = FindFirstObjectByType<Game01Manager>();
    } 

    void Update()
    {
        if (manager != null && !manager.IsPlaying())
        {
            // カウントダウン＆リザルト中は色を通常に固定
            if (rend) rend.material.color = normalColor;
            return;
        }
        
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
            if(manager)
            {
                manager.UpdateHeight(bestHeight);
            }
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
        // ★追加：カウントダウン中・リザルト中は無効
        //if (manager != null && !manager.IsPlaying()) return;
        
        float dt = Time.time - lastBounceTime;
        Debug.Log($"JUMP()入り canTap={canTap}, dt={dt:0.000}");

        if(!canTap || dt > perfectWindow) 
        {
            Debug.Log("→ 受付外で return");
            return;
        }

        float power = impulse;

        if(dt < perfectThreshold)
        {
            power *= perfectBonus;

            rb.linearVelocity = Vector3.zero;
            rb.AddForce(Vector3.up * power, ForceMode.VelocityChange);

            canTap = false;
        }
        if(rend)
        {
            rend.material.color = normalColor;
        }

        Debug.Log($"JUMP発動！ power={power}, elapsed={dt:0.000}");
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