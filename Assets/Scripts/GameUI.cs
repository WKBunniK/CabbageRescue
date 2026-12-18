using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    public CanvasGroup menu;
    public CanvasGroup hud;
    [Min(0.05f)] public float fadeDuration = 0.4f;

    public Text cartText;
    public Text inventoryText;
    public Text result;
    public GameObject restartButton;

    private static bool restarting;

    private void Awake()
    {
        menu.gameObject.SetActive(!restarting);
        hud.alpha = restarting ? 1 : 0;
        Time.timeScale = restarting ? 1 : 0;
        restarting = false;
    }

    public void StartGame()
    {
        if (!menu.interactable) return;
        menu.interactable = false;

        DOTween.Sequence().SetUpdate(true)
            .Append(menu.DOFade(0, fadeDuration))
            .Join(hud.DOFade(1, fadeDuration))
            .OnComplete(() =>
            {
                menu.gameObject.SetActive(false);
                Time.timeScale = 1;
            });
    }

    public void Quit()
    {
        if (!menu.interactable) return;
        menu.interactable = false;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ShowCart(Cart cart)
    {
        cartText.text = $"Прочность  {cart.Health}/{cart.maxHealth}\nДоставлено  {cart.Delivered}/{cart.goal}";
    }

    public void ShowInventory(Inventory bag)
    {
        inventoryText.text = $"Капуста  {bag.Cabbages}\nРемнаборы  {bag.RepairKits}";
    }

    public void Finish(bool won)
    {
        Time.timeScale = 0;
        result.text = won ? "Победа!" : "Поражение";
        restartButton.SetActive(true);
    }

    public void Restart()
    {
        if (restarting) return;
        restarting = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
