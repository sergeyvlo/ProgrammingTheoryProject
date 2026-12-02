using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MainScene
{    
    public class MenuUIHandler : MonoBehaviour
    {
        public Button getDataButton;
        public Button turnOnButton;
        public Button moveButton;
        public Button resetButton;
        public TextMeshProUGUI dataText;
        public GameObject dataContainer;
        
        void Start()
        {            
            moveButton.interactable = false;

            turnOnButton.onClick.AddListener(TurnOn);
            moveButton.onClick.AddListener(Move);
            resetButton.onClick.AddListener(Reset);
            getDataButton.onClick.AddListener(GetData);           
        }       

        private void GetData()
        {
            dataContainer.SetActive(true);
            dataText.text = MainManager.Instance.GetDataInfo();
        }

        private void TurnOn()
        {
            dataContainer.SetActive(false);
            MainManager.Instance.TurnOn();
            moveButton.interactable = true;
        }

        private void Move()
        {
            MainManager.Instance.Move();
        }

        private void Reset()
        {
            dataContainer.SetActive(false);
            MainManager.Instance.Reset();
            moveButton.interactable = false;
        }
                        
        public void BackToMenu()
        {
            SceneManager.LoadScene(0);
        }
    }
}
