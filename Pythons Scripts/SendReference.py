import Client
from ReferenceVideo import analyse_refvid

key_frames = [0, 80, 111, 125, 140, 174, 202, 208, 213, 225]

reference_data = analyse_refvid()

#coordinates from the 10 frames 
selected_frames = [
    reference_data[frame]["coordinates"]
    for frame in key_frames
    if frame in reference_data
]

def send_ref_data():

    #make sure all 10 frames are found 
    if len(selected_frames) != 10:
        print("didnt find all 10 frames")
        return

    print("sending ref to unity")

    client = Client.start_client()

    #clear stored frames in unity for new ones 
    Client. send_data(client, "REFERENCE_RESET")

    #sedn koordinater of each frame 
    for frame in selected_frames:
        Client.send_data(client, "REFERENCE:" + str(frame))
 
    Client.stop_client(client)
    client.close()
    print ("ref data sent")
    
send_ref_data()