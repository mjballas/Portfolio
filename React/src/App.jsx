import { useState, useEffect } from 'react';
import './App.css';

function App() {
  const [projects, setProjects] = useState([]);

  useEffect(() => {
  fetch('http://localhost:5263/api/projects')
    .then((response) => {
      // Log the raw response text first
      return response.text();
    })
    .then((text) => {
      console.log('Raw response:', text); // check what we actually got
      const data = JSON.parse(text);       // parse manually
      setProjects(data);
    })
    .catch((error) => console.error('Error fetching projects:', error));
}, []);


  return (
    <div className="container">
  <h1>My Projects</h1>
  <ul>
    {projects.map((project) => (
      <li key={project.id}>
        <h2>{project.title}</h2>
        <p><strong>Description:</strong> {project.description}</p>
        <p><strong>Tech:</strong> {project.tech}</p>
      </li>
    ))}
  </ul>
</div>
  );
}

export default App;
