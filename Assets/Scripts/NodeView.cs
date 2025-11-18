using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NodeView : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is setting a visual node parameters
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public GameObject tile;
    public GameObject arrow;

    Node m_node;

    [Range(0.0f, 0.5f)]
    public float borderSize = 0.1f;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------
    
    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    public void Init(Node node)
    {
        if (tile)
        {
            gameObject.name = "node (" + node.xIndex + " , " + node.yIndex + ")";
            gameObject.transform.position = node.position;
            gameObject.transform.localScale = new Vector3(1 - borderSize, 1, 1 - borderSize);
            m_node = node;
            EnableObject(arrow, false); 
        }
    }

    public void ColorNode(Color color, GameObject go)
    {
        if (go)
        {
            Renderer rend = go.GetComponent<Renderer>();
            rend.material.color = color;
        }
    }

    public void ColorNode(Color color)
    {
        ColorNode(color, tile);
    }

    private void EnableObject(GameObject go, bool state)
    {
        if(go)
            go.SetActive(state);
    }

    public void ShowArrow(Color color)
    {
        if(m_node != null && m_node.previous != null && arrow != null)
        {
            EnableObject(arrow, true);

            Vector3 dirToPrevious = (m_node.previous.position - m_node.position).normalized;
            arrow.transform.rotation = Quaternion.LookRotation(dirToPrevious);

            Renderer arrowRenderer = arrow.GetComponent<Renderer>();
            if (arrowRenderer)
            {
                arrowRenderer.material.color = color;
            }

        }
    }

    //--------------------------------------
    #endregion
}
