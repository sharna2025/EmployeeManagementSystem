export interface Skill {
    id?: number;
    skillName: string;
    yearsOfExperience: number;
    level: string;
    employeeId?: number;
}

export interface Employee {
    id?: number;
    name: string;
    designation: string;
    joiningDate: string;
    isActive: boolean;
    salary: number;
    imageUrl?: string;
    skills: Skill[];
}