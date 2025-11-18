using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DemoController : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public MapData mapData;
    public Graph graph;

    public Pathfinder pathfinder;

    public int startX = 0;
    public int startY = 0;
    public int goalX = 0;
    public int goalY = 0;

    public float timeStep = 0.3f;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------

    private void Start()
    {
        if (mapData && graph)
        {
            int[,] mapInstance = mapData.MakeMap();
            graph.Init(mapInstance);

            GraphView graphView = graph.gameObject.GetComponent<GraphView>();

            graphView.Init(graph);

            if (graph.IsWithinBounds(startX, startY) && graph.IsWithinBounds(goalX, goalY) && pathfinder)
            {
                Node startNode = graph.nodes[startX, startY];
                Node goalNode = graph.nodes[goalX, goalY];

                pathfinder.Init(graph, graphView, startNode, goalNode);
                StartCoroutine(pathfinder.SearchRoutine(timeStep));
            }
        }
        
    }

    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------

    //--------------------------------------
    #endregion
}
