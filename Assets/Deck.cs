using System.Collections;
using System.Collections.Generic;
using System;
public class Deck {
    public ArrayList cards = new ArrayList();
    Random rng = new Random();

    Dictionary<int, string[]> hardTables = new Dictionary<int, string[]>(){ 
   //  S: stand, H: Hit, D: double, R: surrender      [your card][dealer up card]
   //       A 2 3 4 5 6 7 8 9 T A
    {17, "0 S S S S S S S S S S S".Split(' ')},
    {16, "0 R S S S S S H H R R R".Split(' ')},
    {15, "0 H S S S S S H H H R H".Split(' ')},
    {14, "0 H S S S S S H H H H H".Split(' ')},
    {13, "0 H S S S S S H H H H H".Split(' ')},
    {12, "0 H H H S S S H H H H H".Split(' ')},
    {11, "0 D D D D D D D D D D D".Split(' ')},
    {10, "0 H D D D D D D D D H H".Split(' ')},
    {9,  "0 H H D D D D H H H H H".Split(' ')},
    {8,  "0 H H H H H H H H H H H".Split(' ')}
    };

    Dictionary<int, string[]> softTables = new Dictionary<int, string[]>(){ 
   //  S: Stand, H: Hit, D: Double, B: Double, otherwise stand      [your card][dealer up card]
   //      A 2 3 4 5 6 7 8 9 T A
    {10,"0 S S S S S S S S S S S".Split(' ')},
    {9, "0 S S S S S B S S S S S".Split(' ')},
    {8, "0 H B B B B B S S H H H".Split(' ')},
    {7, "0 H H D D D D H H H H H".Split(' ')},
    {6, "0 H H H D D D H H H H H".Split(' ')},
    {5, "0 H H H D D D H H H H H".Split(' ')},
    {4, "0 H H H H D D H H H H H".Split(' ')},
    {3, "0 H H H H D D H H H H H".Split(' ')},
    };

    Dictionary<int, string[]> pairTables = new Dictionary<int, string[]>(){ 
   //  Y: Split, N: Don't Split, D: Split if DAS is possible      [your card][dealer up card]
   //      A 2 3 4 5 6 7 8 9 T A
    {1, "0 Y Y Y Y Y Y Y Y Y Y Y".Split(' ')},
    {10,"0 N N N N N N N N N N N".Split(' ')},
    {9, "0 N Y Y Y Y Y N Y Y N N".Split(' ')},
    {8, "0 Y Y Y Y Y Y Y Y Y Y Y".Split(' ')},
    {7, "0 N Y Y Y Y Y Y N N N N".Split(' ')},
    {6, "0 N D Y Y Y Y N N N N N".Split(' ')},
    {5, "0 N N N N N N N N N N N".Split(' ')},
    {4, "0 N N N N D D N N N N N".Split(' ')},
    {3, "0 N D D Y Y Y Y N N N N".Split(' ')},
    {2, "0 N D D Y Y Y Y N N N N".Split(' ')},
    };

    Dictionary<int, int> hiLoTables = new Dictionary<int, int>(){
        {2,1},
        {3,1},
        {4,1},
        {5,1},
        {6,1},
        {7,0},
        {8,0},
        {9,0},
        {10,-1},
        {1,-1},
    };

    public Deck(int numDecks){
        string[] values = "2 3 4 5 6 7 8 9 t j q k a".Split(' '); // assemble the deck(s)
        string[] suits = "d s h c".Split(' ');
        foreach (string value_ in values){
            foreach (string suit in suits){
                for (int i=0;i<numDecks;i++){
                    cards.Add(value_ + suit);
                }
            }
        }

        for (int i=2; i<=7; i++){ // Complete the trivial portions of the table
            hardTables.Add(i, "0 H H H H H H H H H H H".Split(' '));
        }
        for (int i=18; i<=20; i++){
            hardTables.Add(i, "0 S S S S S S S S S S S".Split(' '));
        }
    }

    public string randomCard(){
        if (cards.Count == 0){
            return "No Cards";
        }
        int index = rng.Next(0,cards.Count);
        string returnStr = (String)cards[index];
        cards.RemoveAt(index);
        return returnStr;
    }

    public int getValue(string card){
        if (card[0] == 'k' || card[0] == 'j' || card[0] == 'q' || card[0] == 't'){ return 10;}
        if (card[0] == 'a'){ return 1;}
        return card[0] - '0';
    }

    public char hardCheck(int player, int dealer){
        return char.Parse(hardTables[player][dealer]);
    }

    public char softCheck(int player, int dealer){
        return char.Parse(softTables[player][dealer]);
    }

    public char pairCheck(int player, int dealer){
        return char.Parse(pairTables[player][dealer]);
    }

    public int hiLo(int cardVal){
        return hiLoTables[cardVal];
    }

    //public void resetDeck(){

    //}
}