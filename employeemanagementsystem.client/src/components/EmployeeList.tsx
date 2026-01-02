/* eslint-disable @typescript-eslint/no-unused-vars */
/* eslint-disable react-hooks/set-state-in-effect */
import React, { useEffect, useState } from 'react';
import axios from 'axios';
import { Link } from 'react-router-dom';
import type { Employee } from '../models/types';

const EmployeeList: React.FC = () => {
    const [employees, setEmployees] = useState<Employee[]>([]);
    const [loading, setLoading] = useState<boolean>(true);
    const API_URL = "https://localhost:7058/api/employees"; // Apnar port check korun

    const fetchEmployees = async () => {
        try {
            const res = await axios.get(API_URL);
            setEmployees(res.data);
            setLoading(false);
        } catch (err) {
            console.error("Error fetching data", err);
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchEmployees();
    }, []);

    const handleDelete = async (id: number) => {
        if (window.confirm("Are you sure you want to delete?")) {
            try {
                await axios.delete(`${API_URL}/${id}`);
                fetchEmployees(); // List refresh hobe
            } catch (err) {
                alert("Delete failed!");
            }
        }
    };

    if (loading) return <div className="text-center mt-5">Loading...</div>;

    return (
        <div className="card shadow p-4">
            <div className="d-flex justify-content-between align-items-center mb-3">
                <h2>Employee List</h2>
                <Link to="/create" className="btn btn-primary">Add New Employee</Link>
            </div>
            <table className="table table-bordered table-striped">
                <thead className="table-dark">
                    <tr>
                        <th>Photo</th>
                        <th>Name</th>
                        <th>Designation</th>
                        <th>Salary</th>
                        <th>Status</th>
                        <th>Skills</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    {employees.map(emp => (
                        <tr key={emp.id}>
                            <td>
                                {emp.imageUrl && (
                                    <img src={`https://localhost:7xxx${emp.imageUrl}`} alt="emp" width="50" height="50" className="rounded-circle" />
                                )}
                            </td>
                            <td>{emp.name}</td>
                            <td>{emp.designation}</td>
                            <td>{emp.salary}</td>
                            <td>{emp.isActive ? <span className="badge bg-success">Active</span> : <span className="badge bg-danger">Inactive</span>}</td>
                            <td>
                                {emp.skills.map((s, i) => (
                                    <span key={i} className="badge bg-info text-dark me-1">{s.skillName} ({s.level})</span>
                                ))}
                            </td>
                            <td>
                                <Link to={`/edit/${emp.id}`} className="btn btn-warning btn-sm me-2">Edit</Link>
                                <button onClick={() => handleDelete(emp.id!)} className="btn btn-danger btn-sm">Delete</button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};

export default EmployeeList;