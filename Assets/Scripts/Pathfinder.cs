using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Pathfinder : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public enum Mode
    {
        BreadthFirstSearch = 0,
        Dijkstra = 1,
        GreedyBestFirst = 2,
        AStar = 3
    }

    Node m_startNode;
    Node m_goalNode;
    Graph m_graph;
    GraphView m_graphView;

    //Queue<Node> m_frontierNode;
    PriorityQueue<Node> m_frontierNode;
    List<Node> m_exploredNode;
    List<Node> m_pathNode;

    public Color startColor = Color.green;
    public Color goalColor = Color.red;
    public Color frontierColor = Color.magenta;
    public Color exploredColor = Color.gray;
    public Color pathColor = Color.cyan;
    public Color arrowColor = Color.white;
    public Color highlightedArrowColor = Color.yellow;

    public bool showIterations = true;
    public bool showArrows = true;
    public bool showColor = true;
    public bool exitOnGoal = false;

    public bool isComplete = false;
    public Mode mode = Mode.BreadthFirstSearch;

    int m_iteration = 0;

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------
    
    public void Init(Graph graph, GraphView graphView, Node start, Node goal)
    {
        if (graph == null && graphView == null && start == null && goal == null)
            return;

        if (start.nodeType == NodeType.Blocked || goal.nodeType == NodeType.Blocked)
        {
            Debug.LogWarning("PATHFINDER init : start and goal node must be unblocked");
            return;
        }

        m_graph = graph;
        m_graphView = graphView;
        m_startNode = start;
        m_goalNode = goal;

        ShowColors(graphView, start, goal);

        //m_frontierNode = new Queue<Node>();
        m_frontierNode = new PriorityQueue<Node>();
        m_frontierNode.Enqueue(start);
        m_exploredNode = new List<Node>();
        m_pathNode = new List<Node>();

        for (int i = 0; i < m_graph.Width; i++)
        {
            for (int j = 0; j < m_graph.Height; j++)
            {
                m_graph.nodes[i, j].Reset();
            }
        }

        isComplete = false;
        m_iteration = 0;
        m_startNode.distanceTravelled = 0;
    }

    private void ShowColors(GraphView graphView, Node start, Node goal)
    {
        if (graphView == null && start == null && goal == null)
            return;

        if (m_frontierNode != null)
        {
            graphView.ColorNodes(m_frontierNode.ToList(), frontierColor);
        }

        if (m_exploredNode != null)
        {
            graphView.ColorNodes(m_exploredNode.ToList(), exploredColor);
        }

        if(m_pathNode != null && m_pathNode.Count > 0)
        {
            m_graphView.ColorNodes(m_pathNode, pathColor);
        }

        NodeView startNode = graphView.nodeViews[start.xIndex, start.yIndex];
        if (startNode)
            startNode.ColorNode(startColor);

        NodeView goalNode = graphView.nodeViews[goal.xIndex, goal.yIndex];
        if (goalNode)
            goalNode.ColorNode(goalColor);
    }

    private void ShowColors()
    {
        ShowColors(m_graphView, m_startNode, m_goalNode);
    }

    public IEnumerator SearchRoutine(float timeStep = 0.1f)
    {
        float timeStart = Time.time;

        yield return null;

        while (!isComplete)
        {
            if(m_frontierNode.Count > 0)
            {
                Node currentNode = m_frontierNode.Dequeue();
                m_iteration++;

                if (!m_exploredNode.Contains(currentNode))
                    m_exploredNode.Add(currentNode);

                if(mode == Mode.BreadthFirstSearch)
                {
                    ExpandFrontierBreadthFirst(currentNode);
                }
                else if(mode == Mode.Dijkstra)
                {
                    ExpandFrontierDijkstra(currentNode); 
                }
                else if(mode == Mode.GreedyBestFirst)
                {
                    ExpandFrontierGreedyBestFirst(currentNode); 
                }
                else if(mode == Mode.AStar)
                {
                    ExpandFrontierAStar(currentNode); 
                }

                if (m_frontierNode.Contains(m_goalNode))
                {
                    m_pathNode = GetPathNodes(m_goalNode);

                    if(exitOnGoal)
                    {
                        isComplete = true;
                        Debug.Log(mode.ToString() + " took - " + m_goalNode.distanceTravelled + " steps.");
                    }
                }

                if (showIterations)
                {
                    ShowDiagnostic();

                    yield return new WaitForSeconds(timeStep);
                }
            }
            else
            {
                isComplete = true;
            }
        }

        ShowDiagnostic();
        Debug.Log("Time taken to search : " + (Time.time - timeStart));
    }

    private void ShowDiagnostic()
    {
        if (showColor)
        {
            ShowColors();
        }

        if (m_graphView && showArrows)
        {
            m_graphView.ShowNodeArrows(m_frontierNode.ToList(), arrowColor);

            if (m_frontierNode.Contains(m_goalNode))
            {
                m_graphView.ShowNodeArrows(m_pathNode.ToList(), highlightedArrowColor);
            }
        }
    }

    void ExpandFrontierBreadthFirst(Node node)
    {
        if (node != null)
        {
            for (int i = 0; i < node.neighbours.Count; i++)
            {
                if(!m_frontierNode.Contains(node.neighbours[i]) 
                    && !m_exploredNode.Contains(node.neighbours[i]))
                {
                    float distanceToNeighbour = m_graph.GetNodeDistance(node, node.neighbours[i]);
                    float newDistanceTravelled = distanceToNeighbour + node.distanceTravelled;
                    node.neighbours[i].distanceTravelled = newDistanceTravelled;

                    node.neighbours[i].previous = node;
                    node.neighbours[i].priority = m_exploredNode.Count;
                    m_frontierNode.Enqueue(node.neighbours[i]);
                }
            }
        }
    }
    
    void ExpandFrontierDijkstra(Node node)
    {
        if (node != null)
        {
            for (int i = 0; i < node.neighbours.Count; i++)
            {
                if(!m_exploredNode.Contains(node.neighbours[i]))
                {
                    float distanceToNeighbour = m_graph.GetNodeDistance(node, node.neighbours[i]);
                    float newDistanceTravelled= distanceToNeighbour + node.distanceTravelled;

                    if(float.IsPositiveInfinity(node.neighbours[i].distanceTravelled)
                        || newDistanceTravelled < node.neighbours[i].distanceTravelled)
                    {
                        node.neighbours[i].previous = node;
                        node.neighbours[i].distanceTravelled = newDistanceTravelled;
                    }

                    if (!m_frontierNode.Contains(node.neighbours[i])) 
                    {
                        node.neighbours[i].priority = (int)node.neighbours[i].distanceTravelled;
                        m_frontierNode.Enqueue(node.neighbours[i]);
                    }
                }
            }
        }
    }

    void ExpandFrontierGreedyBestFirst(Node node)
    {
        if (node != null)
        {
            for (int i = 0; i < node.neighbours.Count; i++)
            {
                if (!m_frontierNode.Contains(node.neighbours[i])
                    && !m_exploredNode.Contains(node.neighbours[i]))
                {
                    float distanceToNeighbour = m_graph.GetNodeDistance(node, node.neighbours[i]);
                    float newDistanceTravelled = distanceToNeighbour + node.distanceTravelled;
                    node.neighbours[i].distanceTravelled = newDistanceTravelled;

                    node.neighbours[i].previous = node;

                    if(m_graph != null)
                        node.neighbours[i].priority = (int)m_graph.GetNodeDistance(node.neighbours[i], m_goalNode);

                    m_frontierNode.Enqueue(node.neighbours[i]);
                }
            }
        }
    }

    void ExpandFrontierAStar(Node node)
    {
        if (node != null)
        {
            for (int i = 0; i < node.neighbours.Count; i++)
            {
                if (!m_exploredNode.Contains(node.neighbours[i]))
                {
                    float distanceToNeighbour = m_graph.GetNodeDistance(node, node.neighbours[i]);
                    float newDistanceTravelled = distanceToNeighbour + node.distanceTravelled;

                    if (float.IsPositiveInfinity(node.neighbours[i].distanceTravelled)
                        || newDistanceTravelled < node.neighbours[i].distanceTravelled)
                    {
                        node.neighbours[i].previous = node;
                        node.neighbours[i].distanceTravelled = newDistanceTravelled;
                    }

                    if (!m_frontierNode.Contains(node.neighbours[i]) && m_graph != null)
                    {
                        int distanceToGoal = (int)m_graph.GetNodeDistance(node.neighbours[i], m_goalNode);
                        node.neighbours[i].priority = (int)node.neighbours[i].distanceTravelled + distanceToGoal;
                        m_frontierNode.Enqueue(node.neighbours[i]);
                    }
                }
            }
        }
    }


    List<Node> GetPathNodes(Node endNode)
    {
        List<Node> path = new List<Node>();

        if(endNode == null)
        {
            return path;
        }

        path.Add(endNode);

        Node currentNode = endNode.previous;
        while (currentNode != null)
        {
            path.Insert(0, currentNode);
            currentNode = currentNode.previous;
        }

        return path;
    }

    //--------------------------------------
    #endregion
}
