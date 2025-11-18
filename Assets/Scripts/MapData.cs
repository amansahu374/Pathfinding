using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapData : MonoBehaviour
{
    #region Script Summary
    //--------------------------------------
    //this script is generating an array for node placement
    //--------------------------------------
    #endregion

    #region Variable Declaration
    //--------------------------------------

    public int width = 10;
    public int height = 5;

    TextAsset levelData;
    public Texture2D textureMap;

    //--------------------------------------
    #endregion

    #region Unity's Method
    //--------------------------------------
    
    void Awake()
    {
        string levelname = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        levelData = Resources.Load(levelname) as TextAsset;

    }
    
    //--------------------------------------
    #endregion

    #region User Methods
    //--------------------------------------

    public List<string> GetMapFromTextFile(TextAsset tAsset)
    {
        List<string> lines = new List<string>();
        
        if (tAsset)
        {
            string textData = tAsset.text;
            string[] delimiters = { "\r\n", "\n" };
            lines.AddRange(textData.Split(delimiters, System.StringSplitOptions.None));
            lines.Reverse();
        }

        return lines;
    }

    public List<string> GetMapFromTextFile()
    {
        return GetMapFromTextFile(levelData);
    }

    public List<string> GetMapFromTexture(Texture2D texture)
    {
        List<string> lines = new List<string>();
        for (int i = 0; i < texture.height; i++)
        {
            string newLine = "";

            for (int j = 0; j < texture.width; j++)
            {
                if (texture.GetPixel(j, i) == Color.black)
                    newLine += '1';
                else if (texture.GetPixel(j, i) == Color.white)
                    newLine += '0';
                else
                    newLine += ' ';
            }

            lines.Add(newLine);
        }
        return lines;
    }

    public void SetDimension(List<string> textLines)
    {
        height = textLines.Count;

        foreach (var line in textLines)
        {
            if(line.Length > width)
            {
                width = line.Length;
            }
        }
    }

    public int[,] MakeMap()
    {
        List<string> lines = new List<string>();

        if (textureMap)
        {
            lines = GetMapFromTexture(textureMap);
        }
        else
        {
            lines = GetMapFromTextFile();
        }
        SetDimension(lines);
         
        int[,] map = new int[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if(lines[y].Length > x)
                {
                    map[x, y] = (int) char.GetNumericValue(lines[y][x]);
                }
            }
        }
        
        return map;
    }

    //--------------------------------------
    #endregion
}
