using UnityEngine;
using UnityEngine.UI;

namespace KayipAdaKasifleri
{
    public class QuestManager : MonoBehaviour
    {
        [SerializeField] private Text questText;
        private const string ClueKey = "GizemliSahil_Clue";
        private const string TreasureKey = "GizemliSahil_Treasure";

        private void Start()
        {
            if (PlayerPrefs.GetInt(TreasureKey, 0) == 1)
                SetMessage("Bölüm tamamlandı! Harika iş çıkardın!");
            else if (PlayerPrefs.GetInt(ClueKey, 0) == 1)
                SetMessage("Görev: Hazine sandığını bul.");
            else
                SetMessage("Görev: Sahili keşfet ve ilk ipucunu bul.");
        }

        public void CompleteClue()
        {
            PlayerPrefs.SetInt(ClueKey, 1);
            PlayerPrefs.Save();
            SetMessage("İlk ipucunu buldun! Şimdi hazine sandığını ara.");
        }

        public void CompleteTreasure()
        {
            PlayerPrefs.SetInt(ClueKey, 1);
            PlayerPrefs.SetInt(TreasureKey, 1);
            PlayerPrefs.Save();
            SetMessage("Bölüm tamamlandı! Harika iş çıkardın!");
        }

        private void SetMessage(string message)
        {
            if (questText != null) questText.text = message;
            Debug.Log(message);
        }
    }
}
