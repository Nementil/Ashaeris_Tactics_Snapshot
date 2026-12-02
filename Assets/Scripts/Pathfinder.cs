using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Pathfinder
{
    public List<Highlight> FindPath(Highlight start,Highlight end,List<Highlight> searchableTiles)// A -> B (A*) 
    { 
        List<Highlight> openList =new();
        List<Highlight> closedList =new();
        openList.Add(start);
        while (openList.Count > 0)
        {
            Highlight currentOverlay = openList.OrderBy(x=>x.F).First();
            openList.Remove(currentOverlay);
            closedList.Add(currentOverlay);
            if(currentOverlay==end)
            {
                return GetFinishedList(start,end);
            }
            var neighbourTiles=MapManager.Instance.GetNeighbourTiles(currentOverlay,searchableTiles);
            foreach (var neighbour in neighbourTiles)
            {
                if(neighbour.isBlocked || closedList.Contains(neighbour))
                { 
                    continue;
                }
                neighbour.G=GetManhattenDistance(start,neighbour);
                neighbour.H=GetManhattenDistance(end,neighbour);
                neighbour.previous=currentOverlay;
                if(!openList.Contains(neighbour))
                {
                    openList.Add(neighbour);
                }
            }
        }
        return new List<Highlight>(); 
    }
    
    private List<Highlight> GetFinishedList(Highlight start, Highlight end)
    {
        List<Highlight> finishedList=new();
        Highlight currentTile=end;
        while (currentTile!=start)
        {
            finishedList.Add(currentTile);
            currentTile=currentTile.previous;
        }
        finishedList.Reverse();
        return finishedList;
    }

    private int GetManhattenDistance(Highlight start, Highlight neighbours)
    {
        return Mathf.Abs(start.gridLocation.x- neighbours.gridLocation.x)+Mathf.Abs(start.gridLocation.y- neighbours.gridLocation.y);
    }

}
