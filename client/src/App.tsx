import { useEffect, useState } from 'react';
import './App.css'
import type { Activity } from './models/Activity';

function App() {
   const [activities, setActivities] = useState<Activity[]>([]);

   useEffect(() => {
    const controller = new AbortController();
     fetch('https://localhost:5001/api/activities', { signal: controller.signal })
       .then(response => response.json())
       .then(data => setActivities(data))
       .catch(error => console.error('Error fetching activities:', error));

       return () => {
         controller.abort();
       };
   }, []);
   
  return (
    <>
      <h1>Activities</h1>
      <ul>
        {activities.map(activity => (
          <li key={activity.id}>{activity.title}</li>
        ))}
      </ul>
    </>
  )
}

export default App
