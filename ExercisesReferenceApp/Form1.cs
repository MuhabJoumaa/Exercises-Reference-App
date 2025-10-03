using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ExercisesReferenceApp
{
    public partial class Form1 : Form
    {
        private Dictionary<string, List<Exercise>> muscleGroupExercises;
        private List<Exercise> trainingPlan;
        private Exercise selectedExercise;
        private string currentMuscleGroup;
        private Panel humanModelPanel;
        private ListBox exerciseListBox;
        private Panel exerciseDetailsPanel;
        private ListBox trainingPlanListBox;
        private TextBox nameTextBox;
        private TextBox descriptionTextBox;
        private TextBox techniqueTextBox;
        private NumericUpDown approachesNumeric;
        private Button changeButton;
        private Button addToPlanButton;
        private Button deleteFromPlanButton;
        private Label currentMuscleLabel;

        public Form1()
        {
            this.InitializeComponent();
            this.CreateHumanModelSection();
            this.CreateExerciseListSection();
            this.CreateExerciseDetailsSection();
            this.CreateTrainingPlanSection();
            this.InitializeData();
        }

        private void CreateHumanModelSection()
        {
            this.humanModelPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(280, 660),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightGray
            };
            var humanLabel = new Label
            {
                Text = "МАКЕТ ЧЕЛОВЕКА",
                Location = new Point(80, 10),
                Size = new Size(150, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            this.humanModelPanel.Controls.Add(humanLabel);
            this.CreateMusclePictureBox("Голова", new Point(100, 40), Properties.Resources.head, new Size(80, 80));
            this.CreateMusclePictureBox("Руки", new Point(20, 120), Properties.Resources.leftArm, new Size(80, 200));
            this.CreateMusclePictureBox("Руки", new Point(180, 120), Properties.Resources.rightArm, new Size(80, 200));
            this.CreateMusclePictureBox("Грудь", new Point(100, 120), Properties.Resources.chest, new Size(80, 90));
            this.CreateMusclePictureBox("Живот", new Point(100, 210), Properties.Resources.stomach, new Size(80, 110));
            this.CreateMusclePictureBox("Ноги", new Point(100, 320), Properties.Resources.legs, new Size(80, 200));
            this.CreateMusclePictureBox("Ступни", new Point(100, 520), Properties.Resources.feet, new Size(80, 100));
            this.Controls.Add(this.humanModelPanel);
        }

        private void CreateMusclePictureBox(string muscleName, Point location, Image image, Size size)
        {
            var pictureBox = new PictureBox
            {
                Image = image,
                Location = location,
                Size = size,
                SizeMode = PictureBoxSizeMode.Zoom,
                Tag = muscleName
            };
            if (!pictureBox.Tag.Equals("Голова") && !pictureBox.Tag.Equals("Ступни"))
            {
                pictureBox.BorderStyle = BorderStyle.FixedSingle;
                pictureBox.Cursor = Cursors.Hand;
                pictureBox.Click += this.MuscleButton_Click;
            }
            this.humanModelPanel.Controls.Add(pictureBox);
        }

        private void CreateExerciseListSection()
        {
            var exercisePanel = new Panel
            {
                Location = new Point(320, 20),
                Size = new Size(200, 220),
                BorderStyle = BorderStyle.FixedSingle
            };
            var exerciseLabel = new Label
            {
                Text = "Список упражнений:",
                Location = new Point(10, 10),
                Size = new Size(180, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            exercisePanel.Controls.Add(exerciseLabel);
            this.currentMuscleLabel = new Label
            {
                Text = "Выберите группу мышц",
                Location = new Point(10, 35),
                Size = new Size(180, 20),
                ForeColor = Color.Blue
            };
            exercisePanel.Controls.Add(currentMuscleLabel);
            this.exerciseListBox = new ListBox
            {
                Location = new Point(10, 60),
                Size = new Size(180, 150)
            };
            this.exerciseListBox.SelectedIndexChanged += this.ExerciseListBox_SelectedIndexChanged;
            exercisePanel.Controls.Add(this.exerciseListBox);
            this.Controls.Add(exercisePanel);
        }

        private void CreateExerciseDetailsSection()
        {
            this.exerciseDetailsPanel = new Panel
            {
                Location = new Point(320, 260),
                Size = new Size(200, 370),
                BorderStyle = BorderStyle.FixedSingle
            };
            var detailsLabel = new Label
            {
                Text = "Описание упражнения:",
                Location = new Point(10, 10),
                Size = new Size(180, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            this.exerciseDetailsPanel.Controls.Add(detailsLabel);
            var nameLabel = new Label
            {
                Text = "Название:",
                Location = new Point(10, 40),
                Size = new Size(60, 20)
            };
            this.exerciseDetailsPanel.Controls.Add(nameLabel);
            this.nameTextBox = new TextBox
            {
                Location = new Point(10, 60),
                Size = new Size(180, 20),
                ReadOnly = true,
                BackColor = Color.LightGray
            };
            this.exerciseDetailsPanel.Controls.Add(this.nameTextBox);
            var descLabel = new Label
            {
                Text = "Описание:",
                Location = new Point(10, 90),
                Size = new Size(80, 20)
            };
            this.exerciseDetailsPanel.Controls.Add(descLabel);
            this.descriptionTextBox = new TextBox
            {
                Location = new Point(10, 110),
                Size = new Size(180, 50),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            this.exerciseDetailsPanel.Controls.Add(this.descriptionTextBox);
            var techLabel = new Label
            {
                Text = "Техника:",
                Location = new Point(10, 170),
                Size = new Size(80, 20)
            };
            this.exerciseDetailsPanel.Controls.Add(techLabel);
            this.techniqueTextBox = new TextBox
            {
                Location = new Point(10, 190),
                Size = new Size(180, 50),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            this.exerciseDetailsPanel.Controls.Add(this.techniqueTextBox);
            var approachLabel = new Label
            {
                Text = "Подходы:",
                Location = new Point(10, 250),
                Size = new Size(80, 20)
            };
            this.exerciseDetailsPanel.Controls.Add(approachLabel);
            this.approachesNumeric = new NumericUpDown
            {
                Location = new Point(95, 250),
                Size = new Size(60, 20),
                Minimum = 1,
                Maximum = 20,
                Value = 1
            };
            this.exerciseDetailsPanel.Controls.Add(this.approachesNumeric);
            this.changeButton = new Button
            {
                Text = "Изменить",
                Location = new Point(60, 280),
                Size = new Size(80, 30),
                Enabled = false
            };
            this.changeButton.Click += this.ChangeButton_Click;
            this.exerciseDetailsPanel.Controls.Add(this.changeButton);
            this.addToPlanButton = new Button
            {
                Text = "Добавить в план",
                Location = new Point(40, 320),
                Size = new Size(120, 30),
                Enabled = false
            };
            this.addToPlanButton.Click += this.AddToPlanButton_Click;
            this.exerciseDetailsPanel.Controls.Add(this.addToPlanButton);
            this.Controls.Add(this.exerciseDetailsPanel);
        }

        private void CreateTrainingPlanSection()
        {
            var planPanel = new Panel
            {
                Location = new Point(540, 150),
                Size = new Size(200, 400),
                BorderStyle = BorderStyle.FixedSingle
            };
            var planLabel = new Label
            {
                Text = "План тренировок",
                Location = new Point(10, 10),
                Size = new Size(180, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            planPanel.Controls.Add(planLabel);
            this.trainingPlanListBox = new ListBox
            {
                Location = new Point(10, 40),
                Size = new Size(180, 320)
            };
            planPanel.Controls.Add(this.trainingPlanListBox);
            this.deleteFromPlanButton = new Button
            {
                Text = "Удалить упражнение",
                Location = new Point(40, 370),
                Size = new Size(120, 25),
                Enabled = false
            };
            this.deleteFromPlanButton.Click += this.DeleteFromPlanButton_Click;
            planPanel.Controls.Add(this.deleteFromPlanButton);
            this.trainingPlanListBox.SelectedIndexChanged += (s, e) =>
            {
                this.deleteFromPlanButton.Enabled = this.trainingPlanListBox.SelectedItem != null;
            };
            this.Controls.Add(planPanel);
        }

        private void InitializeData()
        {
            this.trainingPlan = new List<Exercise>();
            this.muscleGroupExercises = new Dictionary<string, List<Exercise>>
            {
                ["Руки"] = new List<Exercise>
                {
                    new Exercise("Отжимания", "Базовое упражнение для рук", "Лечь на пол, отжиматься", 4),
                    new Exercise("Подтягивания", "Упражнение на турнике", "Висеть и подтягиваться", 3),
                    new Exercise("Сгибание рук", "Упражнение с гантелями", "Сгибать руки в локтях", 4)
                },
                ["Грудь"] = new List<Exercise>
                {
                    new Exercise("Жим лежа", "Базовое упражнение для груди", "Лежать и жать штангу", 3),
                    new Exercise("Отжимания широким хватом", "Вариант отжиманий", "Отжиматься с широкой постановкой рук", 5),
                    new Exercise("Разводка гантелей", "Изолирующее упражнение", "Разводить гантели лежа", 3)
                },
                ["Живот"] = new List<Exercise>
                {
                    new Exercise("Скручивания", "Упражнение для пресса", "Поднимать корпус лежа", 3),
                    new Exercise("Планка", "Статическое упражнение", "Держать тело в планке", 2),
                    new Exercise("Велосипед", "Динамическое упражнение", "Имитировать езду на велосипеде", 2)
                },
                ["Ноги"] = new List<Exercise>
                {
                    new Exercise("Приседания", "Базовое упражнение для ног", "Приседать с весом или без", 3),
                    new Exercise("Выпады", "Упражнение для ягодиц и ног", "Делать выпады вперед", 6),
                    new Exercise("Подъемы на носки", "Упражнение для икр", "Подниматься на носки", 5)
                }
            };
        }

        private void MuscleButton_Click(object sender, EventArgs e)
        {
            var pictureBox = sender as PictureBox;
            this.currentMuscleGroup = pictureBox.Tag.ToString();
            this.currentMuscleLabel.Text = $"Группа: {this.currentMuscleGroup}";
            this.exerciseListBox.Items.Clear();
            if (this.muscleGroupExercises.ContainsKey(this.currentMuscleGroup))
            {
                foreach (var exercise in this.muscleGroupExercises[this.currentMuscleGroup])
                {
                    this.exerciseListBox.Items.Add(exercise.Name);
                }
            }
            this.ClearExerciseDetails();
        }

        private void ExerciseListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (exerciseListBox.SelectedItem == null || this.currentMuscleGroup == null)
                return;
            string selectedName = this.exerciseListBox.SelectedItem.ToString();
            this.selectedExercise = this.muscleGroupExercises[this.currentMuscleGroup].FirstOrDefault(ex => ex.Name == selectedName);
            if (this.selectedExercise != null)
            {
                this.DisplayExerciseDetails(this.selectedExercise);
                this.changeButton.Enabled = true;
                this.addToPlanButton.Enabled = true;
            }
        }

        private void DisplayExerciseDetails(Exercise exercise)
        {
            this.nameTextBox.Text = exercise.Name;
            this.descriptionTextBox.Text = exercise.Description;
            this.techniqueTextBox.Text = exercise.Technique;
            this.approachesNumeric.Value = exercise.Approaches;
        }

        private void ClearExerciseDetails()
        {
            this.nameTextBox.Clear();
            this.descriptionTextBox.Clear();
            this.techniqueTextBox.Clear();
            this.approachesNumeric.Value = 1;
            this.changeButton.Enabled = false;
            this.addToPlanButton.Enabled = false;
            this.selectedExercise = null;
        }

        private void ChangeButton_Click(object sender, EventArgs e)
        {
            if (this.selectedExercise != null)
            {
                this.selectedExercise.Description = this.descriptionTextBox.Text;
                this.selectedExercise.Technique = this.techniqueTextBox.Text;
                this.selectedExercise.Approaches = (int)this.approachesNumeric.Value;
                foreach (var planExercise in this.trainingPlan)
                {
                    if (planExercise.Name.Equals(this.selectedExercise.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        planExercise.Description = this.selectedExercise.Description;
                        planExercise.Technique = this.selectedExercise.Technique;
                        planExercise.Approaches = this.selectedExercise.Approaches;
                    }
                }
                this.UpdateTrainingPlanDisplay();
                MessageBox.Show("Упражнение обновлено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AddToPlanButton_Click(object sender, EventArgs e)
        {
            if (this.selectedExercise != null)
            {
                bool exerciseExists = this.trainingPlan.Any(ex => ex.Name.Equals(this.selectedExercise.Name, StringComparison.OrdinalIgnoreCase));
                if (exerciseExists)
                {
                    MessageBox.Show("Это упражнение уже добавлено в план тренировок!", "Дубликат", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var exerciseCopy = new Exercise(
                    this.selectedExercise.Name,
                    this.selectedExercise.Description,
                    this.selectedExercise.Technique,
                    this.selectedExercise.Approaches
                );
                this.trainingPlan.Add(exerciseCopy);
                this.UpdateTrainingPlanDisplay();
                MessageBox.Show("Упражнение добавлено в план!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DeleteFromPlanButton_Click(object sender, EventArgs e)
        {
            if (this.trainingPlanListBox.SelectedItem != null)
            {
                int selectedIndex = this.trainingPlanListBox.SelectedIndex;
                this.trainingPlan.RemoveAt(selectedIndex);
                this.UpdateTrainingPlanDisplay();
            }
        }

        private void UpdateTrainingPlanDisplay()
        {
            this.trainingPlanListBox.Items.Clear();
            foreach (var exercise in this.trainingPlan)
            {
                this.trainingPlanListBox.Items.Add($"{exercise.Name} ({exercise.Approaches})");
            }
        }
    }
}
