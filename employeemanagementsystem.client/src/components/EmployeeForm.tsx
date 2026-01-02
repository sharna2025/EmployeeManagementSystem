/* eslint-disable @typescript-eslint/no-unused-vars */
/* eslint-disable @typescript-eslint/no-explicit-any */
import React, { useState, useEffect, type ChangeEvent } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import axios from 'axios';
import type { Skill } from '../models/types';

const EmployeeForm: React.FC = () => {
    const { id } = useParams();
    const navigate = useNavigate();
    const [imageFile, setImageFile] = useState<File | null>(null);

    const [employee, setEmployee] = useState({
        name: '',
        designation: '',
        joiningDate: new Date().toISOString().split('T')[0],
        isActive: true,
        salary: 0
    });

    const [skills, setSkills] = useState<Skill[]>([
        { skillName: '', yearsOfExperience: 0, level: 'Junior' }
    ]);

    useEffect(() => {
        if (id) {
            axios.get(`https://localhost:7xxx/api/employees/${id}`).then(res => {
                const { skills, ...empData } = res.data;
                setEmployee({ ...empData, joiningDate: empData.joiningDate.split('T')[0] });
                setSkills(skills);
            });
        }
    }, [id]);

    const handleEmployeeChange = (e: ChangeEvent<HTMLInputElement>) => {
        const { name, value, type, checked } = e.target;
        setEmployee(prev => ({ ...prev, [name]: type === 'checkbox' ? checked : value }));
    };

    const handleSkillChange = (index: number, e: ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
        const updatedSkills = [...skills];
        const { name, value } = e.target;
        (updatedSkills[index] as any)[name] = value;
        setSkills(updatedSkills);
    };

    const addSkill = () => setSkills([...skills, { skillName: '', yearsOfExperience: 0, level: 'Junior' }]);
    const removeSkill = (index: number) => setSkills(skills.filter((_, i) => i !== index));

    //const handleSubmit = async (e: React.FormEvent) => {
    //    e.preventDefault();
    //    const formData = new FormData();
    //    formData.append('name', employee.name);
    //    formData.append('designation', employee.designation);
    //    formData.append('joiningDate', employee.joiningDate);
    //    formData.append('isActive', String(employee.isActive));
    //    formData.append('salary', String(employee.salary));
    //    if (imageFile) formData.append('image', imageFile);

    //    // SkillsJson match with DTO
    //    formData.append('skillsJson', JSON.stringify(skills));

    //    try {
    //        if (id) await axios.put(`https://localhost:7xxx/api/employees/${id}`, formData);
    //        else await axios.post('https://localhost:7xxx/api/employees', formData);
    //        navigate('/');
    //    } catch (err) { alert("Error saving data"); }
    //};
    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        const formData = new FormData();

        // Server-er DTO property name-er sathe mil rekhe append korun
        formData.append('Name', employee.name);
        formData.append('Designation', employee.designation);
        formData.append('JoiningDate', employee.joiningDate);
        formData.append('IsActive', employee.isActive.toString());
        formData.append('Salary', employee.salary.toString());

        if (imageFile) {
            formData.append('image', imageFile); // DTO te 'image' name chilo
        }

        // Server-e 'SkillsJson' asha korche
        formData.append('SkillsJson', JSON.stringify(skills));

        try {
            const url = id
                ? `https://localhost:7058/api/employees/${id}`
                : `https://localhost:7058/api/employees`;

            if (id) {
                await axios.put(url, formData);
            } else {
                await axios.post(url, formData);
            }

            alert("Saved Successfully!");
            navigate('/');
        } catch (err: any) {
            console.error("Full Error:", err.response?.data || err.message);
            alert(`Error: ${err.response?.data?.message || "Check Console for details"}`);
        }
    };




    return (
        <div className="card p-4 shadow">
            <h2>{id ? "Edit Employee" : "Create Employee"}</h2>
            <form onSubmit={handleSubmit}>
                <div className="row g-3">
                    <div className="col-md-6">
                        <label>Name</label>
                        <input name="name" className="form-control" value={employee.name} onChange={handleEmployeeChange} required />
                    </div>
                    <div className="col-md-6">
                        <label>Designation</label>
                        <input name="designation" className="form-control" value={employee.designation} onChange={handleEmployeeChange} />
                    </div>
                    <div className="col-md-4">
                        <label>Salary</label>
                        <input type="number" name="salary" className="form-control" value={employee.salary} onChange={handleEmployeeChange} />
                    </div>
                    <div className="col-md-4 mt-4">
                        <input type="checkbox" name="isActive" checked={employee.isActive} onChange={handleEmployeeChange} /> Active?
                    </div>
                    <div className="col-md-4">
                        <label>Image</label>
                        <input type="file" className="form-control" onChange={e => setImageFile(e.target.files?.[0] || null)} />
                    </div>
                </div>

                <h4 className="mt-4">Skills (Details)</h4>
                {skills.map((s, i) => (
                    <div key={i} className="row g-2 mb-2 bg-light p-2 border">
                        <div className="col-md-4">
                            <input name="skillName" placeholder="Skill Name" className="form-control" value={s.skillName} onChange={e => handleSkillChange(i, e)} required />
                        </div>
                        <div className="col-md-3">
                            <input name="yearsOfExperience" type="number" className="form-control" value={s.yearsOfExperience} onChange={e => handleSkillChange(i, e)} />
                        </div>
                        <div className="col-md-3">
                            <select name="level" className="form-select" value={s.level} onChange={e => handleSkillChange(i, e)}>
                                <option value="Junior">Junior</option>
                                <option value="Mid">Mid</option>
                                <option value="Senior">Senior</option>
                            </select>
                        </div>
                        <div className="col-md-2">
                            <button type="button" className="btn btn-danger" onClick={() => removeSkill(i)}>Delete</button>
                        </div>
                    </div>
                ))}
                <button type="button" className="btn btn-info btn-sm mt-2" onClick={addSkill}>+ Add Skill</button>
                <div className="mt-4">
                    <button type="submit" className="btn btn-success px-5">Submit</button>
                </div>
            </form>
        </div>
    );
};
export default EmployeeForm;