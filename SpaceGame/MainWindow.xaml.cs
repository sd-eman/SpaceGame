using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace SpaceGame
{
    public sealed partial class MainWindow : Window
    {
        Player player = new Player();

        // Game state variables
        string location = "Start";
        bool gameRunning = false;
        bool showWelcome = true;

        public MainWindow()
        {
            InitializeComponent();
            StoryText.Text = "🚀 AMONG THE STARS 🚀\n\n" +
                           "Welcome to space station!\n\n" +
                           "CREWMATE: Complete 3 tasks\n" +
                           "IMPOSTOR: Get 3 kills\n\n" +
                           "Enter your name and choose role!";
        }
        private void StartBtn_Click(object sender, RoutedEventArgs e)
        {
            // Validate input - name must be filled and role must be selected
            if (string.IsNullOrWhiteSpace(NameBox.Text) || RoleBox.SelectedIndex == -1)
            {
                return;
            }

            player.Name = NameBox.Text;
            player.Role = RoleBox.SelectedIndex == 0 ? "Crewmate" : "Impostor";
            player.Score = 0;
            player.Task1Done = false;
            player.Task2Done = false;
            player.Task3Done = false;

            // Check for welcome msg
            if (WelcomeBox.IsChecked == true)
            {
                showWelcome = true;
            }
            else
            {
                showWelcome = false;
            }

            location = "Cafeteria";
            gameRunning = true;

            // Switch UI from start screen to game screen
            StartPanel.Visibility = Visibility.Collapsed;
            GameButtons.Visibility = Visibility.Visible;

            UpdateStats();
            ShowLocation();
        }
        private void UpdateStats()
        {
            NameText.Text = player.Name;
            RoleText.Text = player.Role;
            ScoreText.Text = player.Score + "/3";
            LocationText.Text = location;
        }
        private void ShowLocation()
        {
            UpdateStats();
            Btn1.Visibility = Visibility.Visible;
            Btn2.Visibility = Visibility.Visible;
            Btn3.Visibility = Visibility.Visible;
            Btn4.Visibility = Visibility.Visible;

            if (location == "Cafeteria")
            {
                if (showWelcome == true)
                {
                    string goal = "";
                    if (player.Role == "Crewmate")
                    {
                        goal = "Complete 3 tasks to save the station!";
                    }
                    else
                    {
                        goal = "Eliminate 3 crew members to win!";
                    }

                    StoryText.Text = "Hello " + player.Name + "! 👋\n\n" +
                                   "You are: " + player.Role + "\n" +
                                   "Goal: " + goal + "\n\n" +
                                   "🍽️ CAFETERIA\n\n" +
                                   "Where do you want to go?";

                    showWelcome = false; // Only show welcome message once
                }
                else
                {
                    StoryText.Text = "🍽️ CAFETERIA\n\nWhere do you want to go?";
                }

                Btn1.Content = "→ Electrical";
                Btn2.Content = "→ Medbay";
                Btn3.Content = "→ Security";

                // Button 4 changes based on role
                if (player.Role == "Crewmate")
                {
                    Btn4.Content = "🚨 Call Meeting";
                }
                else
                {
                    Btn4.Content = "🔪 Kill Crew";
                }
            }
            else if (location == "Electrical")
            {
                StoryText.Text = "⚡ ELECTRICAL ROOM";
                Btn2.Content = "← Back to Cafeteria";
                Btn3.Visibility = Visibility.Collapsed;
                Btn4.Visibility = Visibility.Collapsed;

                // Show different action button based on role
                if (player.Role == "Crewmate")
                {
                    if (player.Task1Done == true)
                    {
                        Btn1.Content = "❌ Already Done";
                    }
                    else
                    {
                        Btn1.Content = "🔧 Fix Wiring";
                    }
                }
                else
                {
                    Btn1.Content = "🔪 Kill Crew";
                }
            }
            else if (location == "Medbay")
            {
                StoryText.Text = "🏥 MEDBAY";
                Btn2.Content = "← Back to Cafeteria";
                Btn3.Visibility = Visibility.Collapsed;
                Btn4.Visibility = Visibility.Collapsed;

                if (player.Role == "Crewmate")
                {
                    if (player.Task2Done == true)
                    {
                        Btn1.Content = "❌ Already Done";
                    }
                    else
                    {
                        Btn1.Content = "🔬 Submit Scan";
                    }
                }
                else
                {
                    Btn1.Content = "🔪 Kill Crew";
                }
            }
            else if (location == "Security")
            {
                StoryText.Text = "📹 SECURITY ROOM";
                Btn2.Content = "← Back to Cafeteria";
                Btn3.Visibility = Visibility.Collapsed;
                Btn4.Visibility = Visibility.Collapsed;

                if (player.Role == "Crewmate")
                {
                    if (player.Task3Done == true)
                    {
                        Btn1.Content = "❌ Already Done";
                    }
                    else
                    {
                        Btn1.Content = "📷 Check Cameras";
                    }
                }
                else
                {
                    Btn1.Content = "🔪 Kill Crew";
                }
            }
        }

        private void Btn1_Click(object sender, RoutedEventArgs e)
        {
            if (gameRunning == false) return;

            if (location == "Cafeteria")
            {
                location = "Electrical";
                ShowLocation();
            }
            else if (location == "Electrical")
            {
                DoAction(1);
            }
            else if (location == "Medbay")
            {
                DoAction(2);
            }
            else if (location == "Security")
            {
                DoAction(3);
            }
        }

        // Button 2 - Navigate to Medbay or return to Cafeteria
        private void Btn2_Click(object sender, RoutedEventArgs e)
        {
            if (gameRunning == false) return;

            if (location == "Cafeteria")
            {
                location = "Medbay";
                ShowLocation();
            }
            else
            {
                location = "Cafeteria";
                ShowLocation();
            }
        }
        private void Btn3_Click(object sender, RoutedEventArgs e)
        {
            if (gameRunning == false) return;

            if (location == "Cafeteria")
            {
                location = "Security";
                ShowLocation();
            }
        }

        private void Btn4_Click(object sender, RoutedEventArgs e)
        {
            if (gameRunning == false) return;

            if (location == "Cafeteria")
            {
                if (player.Role == "Crewmate")
                {
                    ShowMeeting();
                }
                else
                {
                    player.Score = player.Score + 1;

                    if (player.Score >= 3)
                    {
                        GameOver("💀 IMPOSTOR WINS!\n\nYou eliminated the crew!\n\n🔪 Mission Failed");
                    }
                    else
                    {
                        StoryText.Text = "🔪 Crew eliminated!\n\nKills: " + player.Score + "/3";
                        UpdateStats();
                    }
                }
            }
        }
        private void DoAction(int taskNumber)
        {
            if (player.Role == "Crewmate")
            {
                if ((taskNumber == 1 && player.Task1Done) ||
                    (taskNumber == 2 && player.Task2Done) ||
                    (taskNumber == 3 && player.Task3Done))
                {
                    StoryText.Text = "⚠️ Task already done!\n\nGo do other tasks!";
                    return;
                }

                // Mark the specific task as completed
                if (taskNumber == 1) player.Task1Done = true;
                else if (taskNumber == 2) player.Task2Done = true;
                else if (taskNumber == 3) player.Task3Done = true;

                player.Score = player.Score + 1;
                StoryText.Text = "✅ Task completed!\n\nTasks: " + player.Score + "/3";
                UpdateStats();

                if (player.Score >= 3)
                {
                    GameOver("🏆 CREWMATE WINS!\n\nAll tasks completed!\n\n✅ Mission Success");
                }
            }
            else
            {
                player.Score = player.Score + 1;

                if (player.Score >= 3)
                {
                    GameOver("💀 IMPOSTOR WINS!\n\nYou eliminated the crew!\n\n🔪 Mission Failed");
                }
                else
                {
                    StoryText.Text = "🔪 Crew eliminated!\n\nKills: " + player.Score + "/3";
                    UpdateStats();
                }
            }
        }
        private void ShowMeeting()
        {
            StoryText.Text = "🚨 EMERGENCY MEETING!\n\n" +
                           "Red: 'I saw Blue near the body!'\n" +
                           "Blue: 'No! Red is lying!'\n\n" +
                           "Vote using the radio buttons below!";

            GameButtons.Visibility = Visibility.Collapsed;
            VotingPanel.Visibility = Visibility.Visible;
        }

        private void VoteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (RedRadio.IsChecked == true)
            {
                GameOver("🚀 IMPOSTOR EJECTED!\n\nRed was the impostor!\n\n✅ Crew Wins");
            }
            else if (BlueRadio.IsChecked == true)
            {
                GameOver("😱 WRONG PERSON!\n\nBlue was innocent!\n\n❌ Impostor Wins");
            }
            else if (SkipRadio.IsChecked == true)
            {
                VotingPanel.Visibility = Visibility.Collapsed;
                GameButtons.Visibility = Visibility.Visible;
                location = "Cafeteria";
                ShowLocation();
            }
        }

        // End game and show final message
        private void GameOver(string message)
        {
            gameRunning = false;
            StoryText.Text = message;
            GameButtons.Visibility = Visibility.Collapsed;
            VotingPanel.Visibility = Visibility.Collapsed;
            ReplayBtn.Visibility = Visibility.Visible;
        }

        // Reset game to start screen
        private void ReplayBtn_Click(object sender, RoutedEventArgs e)
        {
            location = "Start";
            gameRunning = false;
            showWelcome = true;

            StartPanel.Visibility = Visibility.Visible;
            GameButtons.Visibility = Visibility.Collapsed;
            VotingPanel.Visibility = Visibility.Collapsed;
            ReplayBtn.Visibility = Visibility.Collapsed;

            RedRadio.IsChecked = false;
            BlueRadio.IsChecked = false;
            SkipRadio.IsChecked = false;

            StoryText.Text = "🚀 AMONG THE STARS 🚀\n\n" +
                           "Welcome to space station!\n\n" +
                           "CREWMATE: Complete 3 tasks\n" +
                           "IMPOSTOR: Get 3 kills\n\n" +
                           "Enter your name and choose role!";
        }
    }
}