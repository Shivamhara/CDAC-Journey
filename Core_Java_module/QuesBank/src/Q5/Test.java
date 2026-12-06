package Q5;

public class Test {
    public static String reverse(String s) {
    	StringBuilder res = new StringBuilder();
    	for(int i = s.length()-1;i>=0;i--) {
    		res.append(s.charAt(i));
    	}
    	return res.toString();
    	
    }
	public static void main(String[] args) {
		// TODO Auto-generated method stub
		String s = "Java is easy" ;
		String ar[] = s.split(" ");
		StringBuilder res = new StringBuilder();
		for(String st : ar) {
			res.append(reverse(st));
			res.append(" ");
		}
		
		System.out.println(res.toString());

	}

}
