import sys
import joblib
import numpy as np
import pandas as pd

model = joblib.load("best_model.pkl")
scaler = joblib.load("scaler.pkl")

columns = [
    "Pregnancies", "Glucose", "BloodPressure", "SkinThickness",
    "Insulin", "BMI", "DiabetesPedigreeFunction", "Age"
]

# Komut satırından gelen değerler
values = list(map(float, sys.argv[1:]))

input_df = pd.DataFrame([values], columns=columns)
input_scaled = scaler.transform(input_df)

prob = model.predict_proba(input_scaled)[0][1]

print(prob)
