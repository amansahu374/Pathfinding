using System;
using System.Collections.Generic;
using UnityEngine;

public enum NodeType
{
    Open = 0,
    Blocked = 1
}

public class Node : IComparable<Node>
{
    #region Script Summary
    //--------------------------------------
    //this script is a base of a node
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public NodeType nodeType = NodeType.Open;

    public int xIndex = -1;
    public int yIndex = -1;

    public Vector3 position;
    public float distanceTravelled = Mathf.Infinity;

    public List<Node> neighbours = new List<Node>();

    public Node previous = null;
    public int priority = 0;

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------

    public Node(int xIndex, int yIndex, NodeType nodeType)
    {
        this.xIndex = xIndex;
        this.yIndex = yIndex;
        this.nodeType = nodeType;
    }

    public int CompareTo(Node other)
    {
        if(priority < other.priority)
        {
            return -1;
        }
        else if(priority > other.priority)
        {
            return 1;
        }
        else
        {
            return 0;
        }

    }

    public void Reset()
    {
        previous = null;
    }
    
    //--------------------------------------
    #endregion
}
