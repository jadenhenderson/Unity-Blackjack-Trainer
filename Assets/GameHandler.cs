// if you click the correct or incorrect, they go down or up based on left or right click
// hi-lo card counting

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameHandler : MonoBehaviour
{
    public bool doubleAfterSplit = true;

    public Button dealBtn;
    public Button hitBtn;
    public Button standBtn;
    public Button doubleBtn;
    public Button splitBtn;
    public Button surrenderBtn;
    public Button reshuffledBtn;
    public Image topCard;
    public Image bottomLeftCard;
    public Image bottomRightCard;
    public GameObject cardPrefab;
    public GameObject canvas;
    public Text info;
    public Text correct, incorrect, accuracy;
    public Text count, trueCount, decks;

    public int numDecks;
    public float deckPen;
    Deck deck;
    ArrayList CardImgs = new ArrayList();

    int total = 0;
    int numCorrect = 0;
    int numIncorrect = 0;

    int cardCount = 0;

    string dealer;
    string left;
    ArrayList cardValues = new ArrayList();
    Dictionary<char, bool> btnActive = new Dictionary<char, bool>(){
        {'H', true},
        {'D', true},
        {'S', true},
        {'R', true},
        {'Y', true},
    };
    bool canDouble = true;
    bool canSurrender = true;
    ArrayList splitArr = new ArrayList();

    float lightCooldown = 0f;
    Image btnToReset;
    char charOfBtnToReset;

    //int incrementer = 0;
    //string[] fixedCards = new string[]{"7s","7s","7h","8h","as","3s","5s","6s","2s","8s","4c","5c","6c","7c"};

    void Update() {
        if (lightCooldown > 0f){
            lightCooldown -= Time.deltaTime;
            if (lightCooldown <= 0f){
                Color32 newColor = btnToReset.color;
                newColor.r = (byte)255;
                newColor.g = (byte)255;
                newColor.b = (byte)255;
                if (!btnActive[charOfBtnToReset]){
                    newColor.a = (byte)80;
                }
                btnToReset.color = newColor;
            }
        }
    }

    void Start() {
        deck = new Deck(numDecks);
        topCard.sprite = Resources.Load<Sprite>("Cards/jc");
        bottomLeftCard.sprite = Resources.Load<Sprite>("Cards/js");
        bottomRightCard.sprite = Resources.Load<Sprite>("Cards/as");

        hitBtn.onClick.AddListener(() => actionBtnClicked('H'));
        doubleBtn.onClick.AddListener(() => actionBtnClicked('D'));
        standBtn.onClick.AddListener(() => actionBtnClicked('S'));
        surrenderBtn.onClick.AddListener(() => actionBtnClicked('R'));
        splitBtn.onClick.AddListener(() => actionBtnClicked('Y'));

        dealBtn.onClick.AddListener(dealBtnClicked);
        doubleBtn.onClick.AddListener(hitBtnClicked);
        hitBtn.onClick.AddListener(hitBtnClicked);
        reshuffledBtn.onClick.AddListener(reshuffledBtnClicked);
        splitBtn.onClick.AddListener(splitBtnClicked);
        

        CardImgs.Add(bottomLeftCard); CardImgs.Add(bottomRightCard);

        setBtnStates(new char[]{'H','D','S','R','Y'}, false);
    }

    string drawCard(){
        if (deck.cards.Count <= (int)((1f-deckPen)*numDecks*52)){
            reshuffledBtn.gameObject.SetActive(true);
            deck = new Deck(numDecks);
        }
        string rndCard = deck.randomCard();
        cardCount += deck.hiLo(deck.getValue(rndCard));
        count.text = "Count: " + cardCount;
        trueCount.text = "TCount: " + (cardCount/((float)deck.cards.Count/(float)52)).ToString("0.00");
        decks.text = "Decks: " + ((float)deck.cards.Count/(float)52).ToString("0.00");
        return rndCard;
        //incrementer++;
        //return fixedCards[incrementer-1];
    }

    void dealBtnClicked(){
        if (CardImgs.Count >= 3){
            for (int i=2; i<CardImgs.Count; i++){
                Destroy(((Image)CardImgs[i]).gameObject);
            }
        }
        CardImgs = new ArrayList();
        if ((int)splitArr.Count == 0){dealer = drawCard();}
        left = drawCard();
        if (splitArr.Count > 0){left=(string)splitArr[0];}
        string right = drawCard();
        topCard.sprite = Resources.Load<Sprite>("Cards/" + dealer);
        bottomLeftCard.sprite = Resources.Load<Sprite>("Cards/" + left);
        bottomRightCard.sprite = Resources.Load<Sprite>("Cards/" + right);
        CardImgs.Add(bottomLeftCard); CardImgs.Add(bottomRightCard);

        total = deck.getValue(left) + deck.getValue(right);
        cardValues = new ArrayList();
        cardValues.Add(deck.getValue(left));
        cardValues.Add(deck.getValue(right));
        setBtnStates(new char[]{'H','D','S','R','Y'}, true);
        if (splitArr.Count > 0){
            splitArr.RemoveAt(splitArr.Count-1);
            setBtnStates(new char[]{'R'}, false);
            if (!doubleAfterSplit){
                setBtnStates(new char[]{'D'}, false);
            }
        } else {
            canDouble = true;
            canSurrender = true;
        }
        info.text = "";

        blackjackTest();
    }

    void greenLight(char btn, bool redlight = false){
        if (!redlight){ numCorrect++;}
        // button handling
        Button gameBtn = hitBtn;
        if (btn == 'H'){ gameBtn = hitBtn;}
        if (btn == 'D'){ gameBtn = doubleBtn;}
        if (btn == 'S'){ gameBtn = standBtn;}
        if (btn == 'R'){ gameBtn = surrenderBtn;}
        if (btn == 'Y'){ gameBtn = splitBtn;}

        Color32 btnColor = new Color32(0,255,0,255);
        if (redlight){ btnColor = new Color32(255,0,0,255);}
        Image imgOfBtn = (gameBtn.gameObject.GetComponent(typeof(Image)) as Image);
        imgOfBtn.color = btnColor;
        btnToReset = imgOfBtn;
        charOfBtnToReset = btn;
        lightCooldown = 0.5f;

        // hud handling
        correct.text = "Correct: " + numCorrect;
        incorrect.text = "Incorrect: " + numIncorrect;
        accuracy.text = "Accuracy: " + (((float)numCorrect/((float)(numIncorrect+numCorrect)))*100).ToString("0.0") + "%";
    }

    void redLight(char btn){
        numIncorrect++;
        greenLight(btn, true);
    }

    bool arrContains(char[] arr, char val){
        foreach (char element in arr){
            if (element == val){ return true;}
        }
        return false;
    }

    void setBtnStates(char[] btns, bool on){
        // in-code dictionary
        foreach (char btn in btns){
            btnActive[btn] = on;
        }

        // in-game display
        ArrayList gameBtns = new ArrayList();
        if (arrContains(btns, 'H')){ gameBtns.Add(hitBtn);}
        if (arrContains(btns, 'D')){ gameBtns.Add(doubleBtn);}
        if (arrContains(btns, 'S')){ gameBtns.Add(standBtn);}
        if (arrContains(btns, 'R')){ gameBtns.Add(surrenderBtn);}
        if (arrContains(btns, 'Y')){ gameBtns.Add(splitBtn);}
        
        Color32 btnColor = new Color32(255,255,255,255);
        foreach (Button btn in gameBtns){
            Image img = (btn.gameObject.GetComponent(typeof(Image)) as Image);
            if (!on){
                btnColor = img.color;
                btnColor.a = 80;
                if ((btnColor.r == (byte)255 || btnColor.g == (byte)255) && btnColor.b == (byte)0){ btnColor.a = 255;}
            }
            img.color = btnColor;
        }
    }

    void actionBtnClicked(char btn){
        if (btnActive[btn] == false){ return;}
        // turn the other buttons off if stand/double/surrender
        if (btn == 'S' || btn == 'D' || btn == 'R'){ setBtnStates(new char[]{'H','D','S','R','Y'}, false);}
        int dealerVal = deck.getValue(dealer);

        // can't double/surrender if you have >2 cards
        bool _canDouble = canDouble; bool _canSurrender = canSurrender;
        if (cardValues.Count > 2){ _canDouble = false; _canSurrender = false;}
        // check if split is the move
        if (((int)cardValues[0] == (int)cardValues[1]) && ((int)cardValues.Count == 2)){
            char split = deck.pairCheck((int)cardValues[0], dealerVal);
            if ((split == 'Y' && btn == 'Y') || (split == 'D' && doubleAfterSplit && btn == 'Y')){
                greenLight(btn);
                return;
            } else if ((split == 'N' && btn == 'Y') || (split == 'D' && !doubleAfterSplit && btn == 'Y')) {
                redLight(btn);
                return;
            }
        }

        // check for soft totals
        bool hasAce = false;
        foreach (int i in cardValues){
            if (i == 1) { hasAce = true;}
        }
        if (hasAce && total < 11){
            char soft = deck.softCheck(total, dealerVal);
            // double, otherwise stand
            if (soft == 'B'){
                if (_canDouble){
                    soft = 'D';
                } else {
                    soft = 'S';
                }
            }
            // double, otherwise hit
            if (soft == 'D' && !_canDouble){ soft='H';}
            if (soft == btn){
                greenLight(btn);
                return;
            } else {
                redLight(btn);
                return;
            }
        }

        // check hard totals as last case
        char hard = deck.hardCheck(total, dealerVal);
        if (hard == 'R' && !_canSurrender){ hard = 'H';}
        if (hard == 'D' && !_canDouble){ hard='H';}
        if (hard == btn){
            greenLight(btn);
        } else {
            redLight(btn);
        }
    }

    void reshuffledBtnClicked(){
        cardCount = 0;
        dealBtnClicked();
        reshuffledBtn.gameObject.SetActive(false);
    }

    void blackjackTest(){
        // check for ace
        bool aceExists = false;
        foreach (int card in cardValues){
            if (card == 1){
                aceExists = true;
            }
        }

        // check for blackjacks, 21s, and >21s
        if (total == 11 && aceExists && cardValues.Count == 2){
            info.text = "Blackjack!";
            setBtnStates(new char[]{'H','D','S','R','Y'}, false);
        }
        else if (total == 21 || (total == 11 && aceExists)){
            info.text = "21";
            setBtnStates(new char[]{'H','D','S','R','Y'}, false);
        } else if (total > 21) {
            info.text = "Bust!";
            setBtnStates(new char[]{'H','D','S','R','Y'}, false);
        }
    }
    
    void hitBtnClicked(){
        // gameobject display
        //##if (btnActive['H'] == false){ return;}
        GameObject newCard = Instantiate(cardPrefab, canvas.transform);
        string rndCard = drawCard();
        (newCard.GetComponent(typeof(Image)) as Image).sprite = Resources.Load<Sprite>("Cards/" + rndCard);
        RectTransform trans = newCard.GetComponent(typeof(RectTransform)) as RectTransform;
        trans.anchoredPosition = ((Image)CardImgs[CardImgs.Count-1]).rectTransform.anchoredPosition + new Vector2(100,0);
        CardImgs.Add(newCard.GetComponent(typeof(Image)) as Image);

        // increase total
        total += deck.getValue(rndCard);
        cardValues.Add(deck.getValue(rndCard));

        blackjackTest();
    }

    void splitBtnClicked(){
        // drawing to screen
        string right = drawCard();
        bottomRightCard.sprite = Resources.Load<Sprite>("Cards/" + right);
        // handling new values
        splitArr.Add(left);
        total = deck.getValue(left) + deck.getValue(right);
        cardValues = new ArrayList();
        cardValues.Add(deck.getValue(left)); cardValues.Add(deck.getValue(right));
        char[] illegalBtns;
        if (doubleAfterSplit){
            illegalBtns = new char[]{'R'};
        } else {
            illegalBtns = new char[]{'D','R'};
        }
        setBtnStates(illegalBtns, false);
        canSurrender = false;
        canDouble = doubleAfterSplit;
        blackjackTest();
    }
}
