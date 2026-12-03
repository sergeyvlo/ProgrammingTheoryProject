using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MainScene
{    
    // INHERITANCE
    public class MenuUIHandler : MonoBehaviour
    {
        public Button getDataButton;
        public Button turnOnButton;
        public Button moveButton;
        public Button resetButton;
        public TextMeshProUGUI dataText;
        public GameObject dataContainer;

        private bool isDataShow = false;
        
        void Start()
        {            
            moveButton.interactable = false;

            turnOnButton.onClick.AddListener(TurnOn);
            moveButton.onClick.AddListener(Move);
            resetButton.onClick.AddListener(Reset);
            getDataButton.onClick.AddListener(GetData);           
        }

        void Update()
        {
            if (MainManager.Instance.IsBound)
            {
                Reset();
            }
        }

        // ABSTRACTION
        private void GetData()
        {
            if (!isDataShow)
            {
                dataContainer.SetActive(true);
                dataText.text = MainManager.Instance.GetDataInfo();
            }
            else
            {
                dataContainer.SetActive(false);
            }
            isDataShow = !isDataShow;
        }

        // ABSTRACTION
        private void TurnOn()
        {
            MainManager.Instance.TurnOn();

            dataContainer.SetActive(false);
            moveButton.interactable = true;
            turnOnButton.interactable = false;
            isDataShow = false;
        }

        // ABSTRACTION
        private void Move()
        {
            MainManager.Instance.Move();
            moveButton.interactable = false;
        }

        // ABSTRACTION
        private void Reset()
        {
            MainManager.Instance.Reset();
            MainManager.Instance.IsBound = false;

            dataContainer.SetActive(false);            
            moveButton.interactable = false;
            turnOnButton.interactable = true;
            isDataShow = false;            
        }
                        
        public void BackToMenu()
        {
            SceneManager.LoadScene(0);
        }
    }
}
