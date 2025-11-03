using UnityEngine.SceneManagement;

public static class GameTitleProvider
{
    public static string GetTitle()
    {
        var scene = SceneManager.GetActiveScene().name;
        return scene switch
        {
            "Title_Game01"       => "バウンドボール",
            "Game01_BouncyBall" => "バウンドボール",
            _                    => "ミニゲーム"
        };
    }
}
