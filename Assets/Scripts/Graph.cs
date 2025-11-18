using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Graph : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is generating the nodes using the generated data
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public Node[,] nodes;

    List<Node> walls = new List<Node>();

    int[,] m_mapData;
    int m_width;
    public int Width { get { return m_width; } }
    int m_height;
    public int Height { get { return m_height; } }

    public static readonly Vector2[] allDirections =
    {
        new Vector2(0,1),
        new Vector2(1,1),
        new Vector2(1,0),
        new Vector2(1,-1),
        new Vector2(0,-1),
        new Vector2(-1,-1),
        new Vector2(-1,0),
        new Vector2(-1,1)
    };

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------
    
    void Start()
    {
    }
    
    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    public void Init(int[,] mapData)
    {
        m_mapData = mapData;
        m_width = mapData.GetLength(0);
        m_height = mapData.GetLength(1);

        nodes = new Node[m_width, m_height];

        for (int y = 0; y < m_height; y++)
        {
            for (int x = 0; x < m_width; x++)
            {
                NodeType type = (NodeType)mapData[x, y];
                Node newNode = new Node(x, y, type);

                nodes[x, y] = newNode;
                newNode.position = new Vector3(x, 0, y);

                if(type == NodeType.Blocked)
                {
                    walls.Add(newNode);
                }
            }
        }

        for (int y = 0; y < m_height; y++)
        {
            for (int x = 0; x < m_width; x++)
            {
                if(nodes[x,y].nodeType != NodeType.Blocked)
                {
                    nodes[x, y].neighbours = GetNeighbours(x, y);
                }
            }
        }
    }

    public bool IsWithinBounds(int x, int y)
    {
        return (x >= 0 && x < m_width && y >= 0 && y < m_height);
    }

    public List<Node> GetNeighbours(int x, int y, Node[,] nodeArray, Vector2[] directions)
    {
        List<Node> neighbourNodes = new List<Node>();

        foreach (var dir in directions)
        {
            int newX = x + (int)dir.x;
            int newY = y + (int)dir.y;

            if(IsWithinBounds(newX, newY) && nodeArray[newX, newY] != null 
                && nodeArray[newX, newY].nodeType != NodeType.Blocked)
            {
                neighbourNodes.Add(nodeArray[newX, newY]);
            }
        }

        return neighbourNodes;
    }

    public List<Node> GetNeighbours(int x, int y)
    {
        return GetNeighbours(x, y, nodes, allDirections);
    }

    public float GetNodeDistance(Node source, Node targetNode)
    {
        int dx = Mathf.Abs(source.xIndex - targetNode.xIndex);
        int dy = Mathf.Abs(source.yIndex - targetNode.yIndex);

        int min = Mathf.Min(dx, dy);
        int max = Mathf.Max(dx, dy);

        int diagonalSteps = min;
        int straightSteps = max - min;

        return (1.4f * diagonalSteps + straightSteps);
    }

    public float GetManhattanDistance(Node source, Node targetNode)
    {
        int dx = Mathf.Abs(source.xIndex - targetNode.xIndex);
        int dy = Mathf.Abs(source.yIndex - targetNode.yIndex);

        return (dx + dy);
    }

    //--------------------------------------
    #endregion
}
