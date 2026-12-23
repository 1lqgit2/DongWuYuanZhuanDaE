using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public class OutlineSelection : MonoBehaviour
{
    private Transform highlight;
    private Transform selection;
    private RaycastHit raycastHit;
    private string[] collectables = {"Items"};

    void Update()
    {
        // Highlight
        if (highlight != null)
        {
            if (highlight.gameObject.GetComponent<ItemId>().isOutLine)
            {
                highlight.gameObject.transform.localScale = Vector3.one * 2.5f;
            }
            else
            {
                highlight.gameObject.GetComponent<Outline>().enabled = false;
                highlight = null;
            }
           
        }
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (!EventSystem.current.IsPointerOverGameObject() && Physics.Raycast(ray, out raycastHit)) //Make sure you have EventSystem in the hierarchy before using EventSystem
        {
            highlight = raycastHit.transform;
            if (collectables.Contains(highlight.tag) && highlight != selection)
            {
                if (highlight.gameObject.GetComponent<Outline>() != null)
                {
                    if (highlight.gameObject.GetComponent<ItemId>().isOutLine)
                    {
                        highlight.gameObject.GetComponent<Outline>().enabled = false;
                        highlight.gameObject.transform.localScale = Vector3.one * 2.5f;
                    }
                    else
                    {                      
                        highlight.gameObject.GetComponent<Outline>().enabled = true;
                    }
               
                }
                else if(highlight.gameObject.GetComponent<Outline>() == null && highlight.gameObject.GetComponent<ItemId>().isOutLine == false)
                {
                    Outline outline = highlight.gameObject.AddComponent<Outline>();
                    outline.enabled = true;
                    highlight.gameObject.GetComponent<Outline>().OutlineColor = Color.white;
                    highlight.gameObject.GetComponent<Outline>().OutlineWidth = 5.0f;
                }
            }
            else
            {
                highlight = null;
            }
        }

        // Selection
        if (Input.GetMouseButtonUp(0))
        {
            if (highlight && highlight.gameObject.GetComponent<ItemId>().isOutLine == false)
            {
                if (selection != null)
                {
                    selection.gameObject.GetComponent<Outline>().enabled = false;
                }
                selection = raycastHit.transform;
                selection.gameObject.GetComponent<Outline>().enabled = false;
                highlight = null;
            }
            else
            {
                if (selection && selection.gameObject.GetComponent<ItemId>().isOutLine == false)
                {
                    selection.gameObject.GetComponent<Outline>().enabled = false;
                    selection = null;
                }
            }
        }
    }

}
