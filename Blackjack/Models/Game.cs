namespace Blackjack.Models
{
    public class Game
    {
        private Deck deck;
        private Hand playerHand;
        private Hand dealerHand;
        private int playerHealth;
        private int currentBet;
        private int insuranceBet;

        public Game()
        {
            deck = new Deck();
            deck.Shuffle();
            playerHand = new Hand();
            dealerHand = new Hand();
            playerHealth = 1000;
        }

        public Game(int startingHealth)
        {
            deck = new Deck();
            deck.Shuffle();
            playerHand = new Hand();
            dealerHand = new Hand();
            playerHealth = startingHealth;
        }

        public int GetHealth()
        {
            return playerHealth;
        }

        public bool PlaceBet(int amount)
        {
            if (amount <= 0 || amount > playerHealth)
            {
                return false;
            }

            currentBet = amount;
            return true;
        }

        public int GetCurrentBet()
        {
            return currentBet;
        }

        public bool PlaceInsurance()
        {
            int insuranceCost = currentBet / 2;
            int availableHealth = playerHealth - currentBet;

            if (availableHealth < insuranceCost)
            {
                return false;
            }

            insuranceBet = insuranceCost;
            return true;
        }

        public bool DealerHasBlackjack()
        {
            return dealerHand.GetTotalValue() == 21;
        }

        public void ResolveInsurance()
        {
            if (insuranceBet > 0)
            {
                if (DealerHasBlackjack())
                {
                    int payout = insuranceBet * 2;
                    playerHealth += payout;
                    Console.WriteLine($"Dealer had blackjack. Your insurance bet wins you {payout} HP!");
                }

                else 
                {
                    playerHealth -= insuranceBet;
                    Console.WriteLine($"Dealer didn't have blackjack. Your insurance bet fails. You lose {insuranceBet} HP.");
                }

                insuranceBet = 0;
            }
        }

        public void DealInitialCards()
        {
            playerHand.AddCard(deck.DealCard());
            playerHand.AddCard(deck.DealCard());

            dealerHand.AddCard(deck.DealCard());
            dealerHand.AddCard(deck.DealCard());
        }

        public Card PlayerHit()
        {
            Card newCard = deck.DealCard();
            playerHand.AddCard(newCard);
            return newCard;
        }

        public void DealerTurn()
        {
            while (dealerHand.GetTotalValue() < 17)
            {
                Card newCard = deck.DealCard();
                dealerHand.AddCard(newCard);
            }
        }

        public string DetermineWinner()
        {
            int playerTotal = playerHand.GetTotalValue();
            int dealerTotal = dealerHand.GetTotalValue();
            string result;

            if (playerTotal > 21)
            {
                result = "You busted. Dealer wins. -" + currentBet + " HP";
                playerHealth = Math.Max(0, playerHealth - currentBet);
            }
            else if (dealerTotal > 21)
            {
                result = "Dealer busted. You win! +" + currentBet + " HP";
                playerHealth += currentBet;
            }
            else if (playerTotal > dealerTotal)
            {
                result = "You win! +" + currentBet + " HP";
                playerHealth += currentBet;
            }
            else if (dealerTotal > playerTotal)
            {
                result = "Dealer wins. -" + currentBet + " HP";
                playerHealth = Math.Max(0, playerHealth - currentBet);
            }
            else
            {
                result = "It's a tie!";
            }

            return result;
        }

        public int GetPlayerTotal()
        {
            return playerHand.GetTotalValue();
        }

        public Card GetDealerUpCard()
        {
            return dealerHand.GetFirstCard();
        }

        public Hand GetPlayerHand()
        {
            return playerHand;
        }

        public Hand GetDealerHand()
        {
            return dealerHand;
        }

        public int GetDealerTotal()
        {
            return dealerHand.GetTotalValue();
        }

        public bool IsPlayerBusted()
        {
            return playerHand.GetTotalValue() > 21;
        }

        public bool IsDealerBusted()
        {
            return dealerHand.GetTotalValue() > 21;
        }

        public void StartNewRound()
        {
            playerHand = new Hand();
            dealerHand = new Hand();
            currentBet = 0;
            insuranceBet = 0;
            
            // Reshuffle deck if getting low on cards (fewer than 10 remaining)
            if (deck.GetRemainingCards() < 10)
            {
                deck = new Deck();
                deck.Shuffle();
            }
        }
    }
}