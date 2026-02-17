using System;

class CricketMatch
{
  	int[] playerScores=new int[5];
    int index;

    public void AddScore(int score)
  {
    if(score<0 || score > 50)
    {
      throw new ArgumentException("4Error: Invalid score. Score must be between 0 and 50.");
    }
    if (index >=5)
    {
      throw new ArgumentException("Error: Cannot add more than 5 player scores.");
    }
    playerScores[index++]=score;
  }

  public int TotalScore()
  {
    int total=0;
    foreach (var item in playerScores)
    {
      total+=item;
    }
    return total;

  }


}