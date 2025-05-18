// using Unity.VisualScripting;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShowFightCard : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
  public GameObject CardCanvas;
  [SerializeField] GameObject blankCard;

  // bool ex;
  // Start is called once before the first execution of Update after the MonoBehaviour is created
  public void Start()
  {
    CardCanvas = GameObject.FindGameObjectWithTag("Respawn");
    // ex = false;
  }
  public void OnPointerDown(PointerEventData eventData)
  {
    if (eventData.button == PointerEventData.InputButton.Right)
    {
      // Debug.Log("holding pointer");

      // newcard.transform.localScale = new Vector3(6, 6, 1);
    }
  }
  public void OnPointerUp(PointerEventData eventData)
  {
    if (eventData.button == PointerEventData.InputButton.Right)
    {
      // Debug.Log("releasing pointer");

      Destroy(CardCanvas.transform.GetChild(0).GetChild(0).gameObject);
    }
  }
  public void OnPointerEnter(PointerEventData eventData)
  {
    // if (tim < 0f)
    // // {
    // StartCoroutine(HoverTimer());
    GameObject newcard = Instantiate(blankCard, CardCanvas.transform.GetChild(0));
    // newcard.GetComponentInChildren<Card>().isUnit=false;
    newcard.GetComponent<VisualCard>().Attack.text = gameObject.GetComponent<Card>().CardAttack.ToString();
    newcard.GetComponent<VisualCard>().Health.text = gameObject.GetComponent<Card>().CardHealth.ToString();
    newcard.GetComponent<VisualCard>().Description.text = gameObject.GetComponent<Card>().CardDesc.ToString();
    newcard.GetComponent<VisualCard>().sprite.sprite = gameObject.GetComponent<Card>().CardSprite;

  }
  public void OnPointerExit(PointerEventData eventData)
  {
    // tim = 2f;
    // ex = true;
    Destroy(CardCanvas.transform.GetChild(0).GetChild(0).gameObject);
  }

  // public IEnumerator HoverTimer()
  // {
    // if (ex)
    // {
    //   print("stopped");
    //   yield break;
    // }
    // yield return new WaitForSeconds(2f);
    
    // yield return null;
  // }
}

