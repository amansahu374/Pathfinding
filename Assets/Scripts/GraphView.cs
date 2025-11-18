using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Graph))]
public class GraphView : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is generating the map
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public GameObject nodeViewPrefab;
    public NodeView[,] nodeViews;

    public Color baseColor = Color.white;
    public Color wallColor = Color.black;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------
    
    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    public void Init(Graph graph)
    {
        nodeViews = new NodeView[graph.Width, graph.Height];

        foreach (var node in graph.nodes)
        {
            GameObject instance = Instantiate(nodeViewPrefab, Vector3.zero, Quaternion.identity);
            NodeView nodeView = instance.GetComponent<NodeView>();

            if (nodeView)
            {
                nodeView.Init(node);
                nodeViews[node.xIndex, node.yIndex] = nodeView;

                if(node.nodeType == NodeType.Blocked)
                {
                    nodeView.ColorNode(wallColor);
                }
                else
                {
                    nodeView.ColorNode(baseColor);
                }
            }
        }
    }

    public void ColorNodes(List<Node> nodes, Color color)
    {
        foreach (var n in nodes)
        {
            NodeView nV = nodeViews[n.xIndex, n.yIndex];

            if (nV)
                nV.ColorNode(color);
        }
    }

    public void ShowNodeArrows(Node node, Color color)
    {
        if (node != null)
        {
            NodeView nodeView = nodeViews[node.xIndex, node.yIndex];
            if (nodeView)
                nodeView.ShowArrow(color);
        }
    }

    public void ShowNodeArrows(List<Node> nodes, Color color)
    {
        foreach (var n in nodes)
        {
            ShowNodeArrows(n, color);  
        }
    }

    //--------------------------------------
    #endregion
}
