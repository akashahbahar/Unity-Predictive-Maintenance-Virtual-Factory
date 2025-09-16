import socket
import pandas as pd
from sklearn.ensemble import IsolationForest
import joblib

# Load pre-trained model 
with open('C:/Users/1/Predictive_Maintenance_Virtual_Factory/Assets/Scripts/isolation_forest_model.pkl', 'rb') as model_file:
    model = joblib.load(model_file)

# Function to predict anomaly based on the incoming data
def predict_anomaly(data):
    df = pd.DataFrame([data], columns=['Temperature', 'Vibration', 'RPM'])
    prediction = model.predict(df)
    return 'Anomaly' if prediction[0] == -1 else 'Normal'

# Set up socket server
server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
server.bind(('localhost', 65432))  # Bind to localhost on port 65432
server.listen(1)
print('Server listening on port 65432...')

# Accept connections
conn, addr = server.accept()
print(f'Connected by {addr}')

with conn:
    while True:
        try:
            # Receive data from the client(Unity)
            data = conn.recv(1024).decode().strip()
            if not data:
                break

            # Convert data to a list of floats
            sensor_data = list(map(float, data.split(',')))

            # Predict anomaly
            result = predict_anomaly(sensor_data)

            # Send the result back to the client(Unity)
            conn.sendall((result + '\n').encode())
        except Exception as e:
            print(f'Error: {e}')
            break

        #conn.close()