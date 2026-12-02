using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class RangeFinder 
{
    public List<Highlight> GetTilesInRange(Highlight startingTile,int range)
    {
        var inRangeTiles= new List<Highlight>();
        int stepCount=0;

        inRangeTiles.Add(startingTile);

        var tileForPreviousStep = new List<Highlight>
        {
            startingTile
        };

        while (stepCount < range)
        {
            var surroundingTiles =new List<Highlight>();
            foreach (var item in tileForPreviousStep)
            {
                surroundingTiles.AddRange(MapManager.Instance.GetNeighbourTiles(item,new List<Highlight>()));
            }

            inRangeTiles.AddRange(surroundingTiles);
            tileForPreviousStep = surroundingTiles.Distinct().ToList();
            stepCount++;
        }
        return inRangeTiles.Distinct().ToList();
    }
}
