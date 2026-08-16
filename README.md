# Human-Computer Interaction: Reaction Time Empirical Study

## Overview
This project is an empirical research prototype designed to measure human reaction times to visual stimuli. It explores the biological and cognitive limits of user response and demonstrates the data collection pipeline from a simulated 3D environment to statistical analysis.

## Tech Stack
* **Prototyping & Simulation:** Unity Engine (C#)
* **Data Analysis & Visualization:** R / RStudio
* **Data Format:** Raw CSV generation

## Methodology
1. **The Stimulus:** A 3D application built in Unity presents a neutral stimulus (white cube) that shifts to a target state (red cube) after a randomized delay (2.0s - 5.0s) to prevent anticipatory actions.
2. **Data Collection:** The C# script captures the exact millisecond of the user's input (mouse click) post-stimulus, calculates the delta, and appends the trial data sequentially to a `.csv` file.
3. **Statistical Analysis:** The raw data is imported into RStudio, where outliers (responses > 0.5s) are filtered out to maintain data integrity.

## Results & Observations
* **Average Reaction Time:** ~0.223 seconds (Standard Deviation: 0.05).
* **Distribution Asymmetry:** The resulting histogram demonstrates a classic right-skewed (positive) distribution. This aligns with standard HCI and psychological findings, illustrating the biological "floor effect" (the physiological limit of visual processing and motor response) while allowing for infinite variance on the slower end due to micro-distractions.

## How to Run the Analysis
1. Clone this repository.
2. The raw data is located in the root folder as `resultados_experimento.csv`.
3. Open RStudio and run the data cleaning and histogram generation script to visualize the asymmetrical distribution.
